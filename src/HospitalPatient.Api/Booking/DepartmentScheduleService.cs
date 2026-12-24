using HospitalPatient.Api.Infrastructure;
using SqlSugar;

namespace HospitalPatient.Api.Booking;

public sealed record DepartmentScheduleRuleDto(
    string DepartmentId, string DepartmentName, int WeekDay, string Period,
    string StartTime, string EndTime, bool IsActive);
public sealed record SaveDepartmentScheduleRulesRequest(IReadOnlyList<DepartmentScheduleRuleDto> Rules);

public sealed class DepartmentScheduleService(ISqlSugarClient db)
{
    private const int UnlimitedSlots = int.MaxValue;

    public IReadOnlyList<DepartmentScheduleRuleDto> GetRules()
    {
        var departments = db.Queryable<DepartmentEntity>().Where(x => x.IsActive).ToList();
        var rules = db.Queryable<DepartmentScheduleRuleEntity>().ToList();
        return (from d in departments
                from day in Enumerable.Range(1, 7)
                from period in new[] { "上午", "下午" }
                let rule = rules.FirstOrDefault(x => x.DepartmentId == d.Id && x.WeekDay == day && x.Period == period)
                select new DepartmentScheduleRuleDto(
                    d.Id, d.Name, day, period,
                    (rule?.StartTime ?? (period == "上午" ? TimeSpan.FromHours(8) : TimeSpan.FromHours(14))).ToString(@"hh\:mm"),
                    (rule?.EndTime ?? (period == "上午" ? TimeSpan.FromHours(12) : new TimeSpan(17, 30, 0))).ToString(@"hh\:mm"),
                    rule?.IsActive ?? false))
            .ToList();
    }

    public void SaveRules(IReadOnlyList<DepartmentScheduleRuleDto> rows)
    {
        if (rows.Count != 56)
            throw new InvalidOperationException("必须提交四个科室、七天、上午和下午的完整排班配置。");

        var departments = db.Queryable<DepartmentEntity>().Where(x => x.IsActive).ToList();
        if (departments.Count != 4 || departments.Select(x => x.Name).Except(new[] { "内科", "外科", "妇科", "儿科" }).Any())
            throw new InvalidOperationException("启用的科室必须是内科、外科、妇科、儿科四个科室。");

        var seen = new HashSet<string>(StringComparer.Ordinal);
        var entities = new List<DepartmentScheduleRuleEntity>();
        foreach (var row in rows)
        {
            if (!departments.Any(x => x.Id == row.DepartmentId)
                || row.WeekDay is < 1 or > 7
                || row.Period is not ("上午" or "下午")
                || !TimeSpan.TryParse(row.StartTime, out var start)
                || !TimeSpan.TryParse(row.EndTime, out var end)
                || start >= end)
                throw new InvalidOperationException("排班规则包含无效科室、星期、时段或时间。");

            var key = $"{row.DepartmentId}|{row.WeekDay}|{row.Period}";
            if (!seen.Add(key)) throw new InvalidOperationException("排班规则存在重复配置。");
            if (row.Period == "上午" && (start < TimeSpan.FromHours(5) || end > TimeSpan.FromHours(12)))
                throw new InvalidOperationException("上午时段必须在 05:00 至 12:00 之间。");
            if (row.Period == "下午" && (start < TimeSpan.FromHours(12) || end > TimeSpan.FromHours(23)))
                throw new InvalidOperationException("下午时段必须在 12:00 至 23:00 之间。");

            entities.Add(new DepartmentScheduleRuleEntity
            {
                Id = Guid.NewGuid().ToString("N"),
                DepartmentId = row.DepartmentId,
                WeekDay = row.WeekDay,
                Period = row.Period,
                StartTime = start,
                EndTime = end,
                IsActive = row.IsActive
            });
        }

        db.Ado.BeginTran();
        try
        {
            db.Deleteable<DepartmentScheduleRuleEntity>().ExecuteCommand();
            db.Insertable(entities).ExecuteCommand();
            // Rebuild only unbooked future generated rows. Booked records and legacy doctor schedules are retained.
            db.Deleteable<ScheduleEntity>()
                .Where(x => x.DoctorId == null && x.VisitDate >= DateTime.Today
                    && x.BookedCount == 0 && x.Status == "Available")
                .ExecuteCommand();
            db.Ado.CommitTran();
        }
        catch
        {
            db.Ado.RollbackTran();
            throw;
        }
        EnsureGenerated();
    }

    public void EnsureGenerated()
    {
        var departments = db.Queryable<DepartmentEntity>().Where(x => x.IsActive).ToList();
        var rules = db.Queryable<DepartmentScheduleRuleEntity>().Where(x => x.IsActive).ToList();
        if (departments.Count == 0 || rules.Count == 0) return;

        var today = DateTime.Today;
        var existing = db.Queryable<ScheduleEntity>()
            .Where(x => x.DoctorId == null && x.VisitDate >= today && x.VisitDate <= today.AddDays(6))
            .ToList();
        var pending = new List<ScheduleEntity>();
        for (var offset = 0; offset < 7; offset++)
        {
            var date = today.AddDays(offset);
            var weekDay = date.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)date.DayOfWeek;
            foreach (var rule in rules.Where(x => x.WeekDay == weekDay))
            {
                var key = $"{rule.DepartmentId}|{date:yyyyMMdd}|{rule.Period}";
                if (existing.Any(x => x.ScheduleKey == key)) continue;
                pending.Add(new ScheduleEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    DoctorId = null,
                    DepartmentId = rule.DepartmentId,
                    ScheduleKey = key,
                    VisitDate = date,
                    Period = rule.Period,
                    StartTime = rule.StartTime,
                    EndTime = rule.EndTime,
                    TotalSlots = UnlimitedSlots,
                    BookedCount = 0,
                    Fee = 0m,
                    Status = "Available"
                });
            }
        }
        if (pending.Count == 0) return;
        try { db.Insertable(pending).ExecuteCommand(); }
        catch (Exception) {
            // A unique schedule_key protects generation if two API instances run simultaneously.
            // Re-querying on the next request completes any rows not inserted by the competing instance.
        }
    }

    public IReadOnlyList<ScheduleDto> GetSchedules(string departmentId, DateTime? date)
    {
        EnsureGenerated();
        var query = db.Queryable<ScheduleEntity>()
            .Where(x => x.DoctorId == null && x.DepartmentId == departmentId
                && x.Status == "Available" && x.VisitDate >= DateTime.Today
                && x.VisitDate <= DateTime.Today.AddDays(6));
        if (date.HasValue) query = query.Where(x => x.VisitDate == date.Value.Date);
        var department = db.Queryable<DepartmentEntity>().First(x => x.Id == departmentId);
        if (department is null) return [];
        return query.OrderBy(x => x.VisitDate).OrderBy(x => x.StartTime).ToList()
            .Select(x => new ScheduleDto(x.Id, department.Id, department.Name,
                x.VisitDate.ToString("yyyy-MM-dd"), x.Period,
                x.StartTime.ToString(@"hh\:mm") + "-" + x.EndTime.ToString(@"hh\:mm"), x.Fee, int.MaxValue, x.Status))
            .ToList();
    }
}
