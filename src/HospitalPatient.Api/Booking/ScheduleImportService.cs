using System.Globalization;
using System.Text;
using ClosedXML.Excel;
using HospitalPatient.Api.Infrastructure;
using SqlSugar;

namespace HospitalPatient.Api.Booking;

public sealed class ScheduleImportService(ISqlSugarClient db)
{
    private const int MaxRows = 5000;
    private sealed record RawRow(int RowNumber, string Department, string Doctor,
        string Date, string Period, string Start, string End, string Slots);

    public ScheduleImportPreviewResult Preview(byte[] content, string extension)
    {
        var rawRows = extension.ToLowerInvariant() switch
        {
            ".xlsx" => ReadExcel(content),
            ".csv" => ReadCsv(content),
            _ => throw new InvalidOperationException("仅支持 .xlsx 或 .csv 文件。")
        };

        if (rawRows.Count == 0)
            throw new InvalidOperationException("文件中没有可导入的数据行。");
        if (rawRows.Count > MaxRows)
            throw new InvalidOperationException($"单次最多导入 {MaxRows} 行。");

        var departments = db.Queryable<DepartmentEntity>().Where(x => x.IsActive).ToList();
        var doctors = db.Queryable<DoctorEntity>().Where(x => x.IsActive).ToList();
        var minDate = DateTime.Today;
        var maxDate = minDate.AddDays(365);
        var dateRows = new List<(RawRow Raw, string DepartmentName, string DoctorName,
            string DoctorId, DateTime Date, string Period, TimeSpan Start, TimeSpan End, int Slots, List<string> Errors)>();

        foreach (var raw in rawRows)
        {
            var errors = new List<string>();
            var matchingDepartments = departments.Where(x => x.Name == raw.Department.Trim()).ToList();
            var department = matchingDepartments.Count == 1 ? matchingDepartments[0] : null;
            if (matchingDepartments.Count == 0)
                errors.Add("科室不存在或未启用。");
            else if (matchingDepartments.Count > 1)
                errors.Add("科室名称不唯一，请先完善科室数据。");

            List<DoctorEntity> matchingDoctors = department is null ? [] :
                doctors.Where(x => x.DepartmentId == department.Id && x.Name == raw.Doctor.Trim()).ToList();
            var doctor = matchingDoctors.Count == 1 ? matchingDoctors[0] : null;
            if (matchingDoctors.Count == 0)
                errors.Add("该科室下找不到此医生，或医生未启用。");
            else if (matchingDoctors.Count > 1)
                errors.Add("医生姓名不唯一，请先完善医生基础资料。");

            if (!DateTime.TryParse(raw.Date, CultureInfo.GetCultureInfo("zh-CN"),
                    DateTimeStyles.None, out var date)
                && !DateTime.TryParseExact(raw.Date, ["yyyy-MM-dd", "yyyy/M/d", "yyyy/M/dd"],
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                errors.Add("出诊日期格式错误，应为 yyyy-MM-dd。");
                date = DateTime.MinValue;
            }
            else if (date.Date < minDate || date.Date > maxDate)
                errors.Add("出诊日期必须在今天至未来 365 天内。");

            var period = NormalizePeriod(raw.Period);
            if (period is null)
                errors.Add("时段只能填写 上午 或 下午。");

            if (!TimeSpan.TryParse(raw.Start, CultureInfo.InvariantCulture, out var start))
            {
                errors.Add("开始时间格式错误，应为 HH:mm。");
                start = TimeSpan.Zero;
            }
            if (!TimeSpan.TryParse(raw.End, CultureInfo.InvariantCulture, out var end))
            {
                errors.Add("结束时间格式错误，应为 HH:mm。");
                end = TimeSpan.Zero;
            }
            if (start >= end || end > TimeSpan.FromDays(1))
                errors.Add("结束时间必须晚于开始时间。");
            if (period == "上午" && (start < TimeSpan.FromHours(5) || end > TimeSpan.FromHours(12)))
                errors.Add("上午排班时间应位于 05:00–12:00。");
            if (period == "下午" && (start < TimeSpan.FromHours(12) || end > TimeSpan.FromHours(23)))
                errors.Add("下午排班时间应位于 12:00–23:00。");

            if (!int.TryParse(raw.Slots, out var slots) || slots < 1 || slots > 500)
            {
                errors.Add("号源总数必须是 1–500 的整数。");
                slots = 0;
            }

            dateRows.Add((raw, raw.Department.Trim(), raw.Doctor.Trim(), doctor?.Id ?? "",
                date.Date, period ?? raw.Period, start, end, slots, errors));
        }

        var validDates = dateRows.Where(x => x.Date != DateTime.MinValue).Select(x => x.Date).ToList();
        if (validDates.Count > 0)
        {
            var existing = db.Queryable<ScheduleEntity>()
                .Where(x => x.VisitDate >= validDates.Min() && x.VisitDate <= validDates.Max())
                .ToList();
            var seenRows = new List<(string DoctorId, DateTime Date, TimeSpan Start, TimeSpan End)>();
            foreach (var row in dateRows)
            {
                if (row.Errors.Count > 0) continue;
                if (seenRows.Any(x => x.DoctorId == row.DoctorId && x.Date == row.Date
                    && row.Start < x.End && row.End > x.Start))
                    row.Errors.Add("文件内存在重复或时间重叠的排班。");
                seenRows.Add((row.DoctorId, row.Date, row.Start, row.End));
                if (existing.Any(x => x.DoctorId == row.DoctorId && x.VisitDate.Date == row.Date
                    && row.Start < x.EndTime && row.End > x.StartTime))
                    row.Errors.Add("与数据库中已有排班时间重叠。");
            }
        }

        var rows = dateRows.Select(x => new ScheduleImportPreviewRow(
            x.Raw.RowNumber, x.DepartmentName, x.DoctorName,
            x.Date == DateTime.MinValue ? x.Raw.Date : x.Date.ToString("yyyy-MM-dd"),
            x.Period, x.Start.ToString(@"hh:mm"), x.End.ToString(@"hh:mm"),
            x.Slots, x.DoctorId, x.Errors.Count == 0, x.Errors)).ToList();

        return new(rows.Count, rows.Count(x => x.IsValid), rows.Count(x => !x.IsValid), rows);
    }

    public ScheduleImportCommitResult Commit(IReadOnlyList<ScheduleImportCommitRow> rows)
    {
        if (rows.Count == 0 || rows.Count > MaxRows)
            throw new InvalidOperationException("导入行数无效。");

        var doctors = db.Queryable<DoctorEntity>().Where(x => x.IsActive).ToList();
        var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < rows.Count; i++)
        {
            var row = rows[i]
        {
            if (!doctors.Any(x => x.Id == row.DoctorId))
                throw new InvalidOperationException($"医生 {row.DoctorId} 不存在或已停用。");
            if (row.VisitDate.Date < DateTime.Today || row.VisitDate.Date > DateTime.Today.AddDays(365))
                throw new InvalidOperationException("排班日期超出允许范围。");
            if (row.TotalSlots is < 1 or > 500 || row.StartTime >= row.EndTime)
                throw new InvalidOperationException("号源数量或时间范围无效。");
            if (row.Period is not ("上午" or "下午"))
                throw new InvalidOperationException("时段值无效。");
            if (row.Period == "上午" && (row.StartTime < TimeSpan.FromHours(5) || row.EndTime > TimeSpan.FromHours(12)))
                throw new InvalidOperationException("上午排班时间范围无效。");
            if (row.Period == "下午" && (row.StartTime < TimeSpan.FromHours(12) || row.EndTime > TimeSpan.FromHours(23)))
                throw new InvalidOperationException("下午排班时间范围无效。");
            var key = $"{row.DoctorId}|{row.VisitDate:yyyy-MM-dd}|{row.StartTime}|{row.EndTime}";
            if (!keys.Add(key))
                throw new InvalidOperationException("提交数据中存在重复排班。");
            if (rows.Take(i).Any(x => x.DoctorId == row.DoctorId && x.VisitDate.Date == row.VisitDate.Date
                && row.StartTime < x.EndTime && row.EndTime > x.StartTime))
                throw new InvalidOperationException("提交数据中存在时间重叠的排班。");
        }

        db.Ado.BeginTran();
        try
        {
            var min = rows.Min(x => x.VisitDate).Date;
            var max = rows.Max(x => x.VisitDate).Date;
            var existing = db.Queryable<ScheduleEntity>()
                .Where(x => x.VisitDate >= min && x.VisitDate <= max).ToList();
            foreach (var row in rows)
            {
                if (existing.Any(x => x.DoctorId == row.DoctorId && x.VisitDate.Date == row.VisitDate.Date
                    && row.StartTime < x.EndTime && row.EndTime > x.StartTime))
                    throw new InvalidOperationException($"医生 {row.DoctorId} 在 {row.VisitDate:yyyy-MM-dd} 存在时间冲突。");
            }

            var entities = rows.Select(row => new ScheduleEntity
            {
                Id = Guid.NewGuid().ToString("N"),
                DoctorId = row.DoctorId,
                VisitDate = row.VisitDate.Date,
                Period = row.Period,
                StartTime = row.StartTime,
                EndTime = row.EndTime,
                TotalSlots = row.TotalSlots,
                BookedCount = 0,
                Fee = 0m,
                Status = "Available"
            }).ToList();

            db.Insertable(entities).ExecuteCommand();
            db.Ado.CommitTran();
            return new(entities.Count, entities.Select(x => x.Id).ToList());
        }
        catch
        {
            db.Ado.RollbackTran();
            throw;
        }
    }

    public IReadOnlyList<AdminScheduleDto> GetSchedules(DateTime? from, DateTime? to, string? departmentId)
    {
        var schedules = db.Queryable<ScheduleEntity>()
            .Where(x => !from.HasValue || x.VisitDate >= from.Value.Date)
            .Where(x => !to.HasValue || x.VisitDate <= to.Value.Date)
            .OrderBy(x => x.VisitDate).OrderBy(x => x.StartTime).ToList();
        var doctors = db.Queryable<DoctorEntity>().ToList().ToDictionary(x => x.Id);
        var departments = db.Queryable<DepartmentEntity>().ToList().ToDictionary(x => x.Id);
        return schedules.Where(s => doctors.ContainsKey(s.DoctorId)
                && departments.ContainsKey(doctors[s.DoctorId].DepartmentId)
                && (string.IsNullOrWhiteSpace(departmentId)
                    || doctors[s.DoctorId].DepartmentId == departmentId))
            .Select(s =>
            {
                var doctor = doctors[s.DoctorId];
                var department = departments[doctor.DepartmentId];
                return new AdminScheduleDto(s.Id, department.Name, doctor.Name, doctor.Title,
                    s.VisitDate, s.Period, s.StartTime, s.EndTime, s.TotalSlots,
                    s.BookedCount, s.TotalSlots - s.BookedCount, s.Status);
            }).ToList();
    }

    private static string? NormalizePeriod(string value) => value.Trim().ToUpperInvariant() switch
    {
        "上午" or "AM" or "MORNING" => "上午",
        "下午" or "PM" or "AFTERNOON" => "下午",
        _ => null
    };

    private static List<RawRow> ReadExcel(byte[] bytes)
    {
        using var stream = new MemoryStream(bytes);
        using var workbook = new XLWorkbook(stream);
        var sheet = workbook.Worksheets.FirstOrDefault()
            ?? throw new InvalidOperationException("Excel 文件没有工作表。");
        var headers = sheet.Row(1).CellsUsed().ToDictionary(
            c => NormalizeHeader(c.GetString()), c => c.Address.ColumnNumber);
        int Column(params string[] names)
        {
            foreach (var name in names)
                if (headers.TryGetValue(NormalizeHeader(name), out var index)) return index;
            return 0;
        }
        var columns = new[] {
            Column("科室名称", "departmentName"), Column("医生姓名", "doctorName"),
            Column("出诊日期", "visitDate"), Column("时段", "period"),
            Column("开始时间", "startTime"), Column("结束时间", "endTime"),
            Column("号源总数", "totalSlots")
        };
        if (columns.Any(x => x == 0))
            throw new InvalidOperationException("缺少必需列，请使用系统提供的排班导入模板。");
        var lastRow = sheet.LastRowUsed()?.RowNumber() ?? 1;
        var rows = new List<RawRow>();
        for (var r = 2; r <= lastRow; r++)
        {
            string V(int i)
            {
                var cell = sheet.Cell(r, columns[i]);
                if (cell.DataType == XLDataType.DateTime && i == 2)
                    return cell.GetDateTime().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                if (cell.DataType == XLDataType.DateTime && i is 4 or 5)
                    return cell.GetDateTime().ToString("HH:mm", CultureInfo.InvariantCulture);
                return cell.GetFormattedString().Trim();
            }
            var values = Enumerable.Range(0, 7).Select(V).ToArray();
            if (values.All(string.IsNullOrWhiteSpace)) continue;
            rows.Add(new(r, values[0], values[1], values[2], values[3], values[4], values[5], values[6]));
        }
        return rows;
    }

    private static List<RawRow> ReadCsv(byte[] bytes)
    {
        var text = Encoding.UTF8.GetString(bytes).TrimStart('\uFEFF');
        var lines = text.Split(["\r\n", "\n", "\r"], StringSplitOptions.None);
        if (lines.Length < 2) return [];
        var headers = ParseCsvLine(lines[0]).Select((x, i) => (Name: NormalizeHeader(x), Index: i))
            .ToDictionary(x => x.Name, x => x.Index);
        int Column(params string[] names)
        {
            foreach (var name in names)
                if (headers.TryGetValue(NormalizeHeader(name), out var index)) return index;
            return -1;
        }
        var columns = new[] {
            Column("科室名称", "departmentName"), Column("医生姓名", "doctorName"),
            Column("出诊日期", "visitDate"), Column("时段", "period"),
            Column("开始时间", "startTime"), Column("结束时间", "endTime"),
            Column("号源总数", "totalSlots")
        };
        if (columns.Any(x => x < 0))
            throw new InvalidOperationException("缺少必需列，请使用系统提供的排班导入模板。");
        var rows = new List<RawRow>();
        for (var i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;
            var values = ParseCsvLine(lines[i]);
            string V(int index) => columns[index] < values.Count ? values[columns[index]].Trim() : "";
            var fields = Enumerable.Range(0, 7).Select(V).ToArray();
            rows.Add(new(i + 1, fields[0], fields[1], fields[2], fields[3], fields[4], fields[5], fields[6]));
        }
        return rows;
    }

    private static string NormalizeHeader(string value) => value.Trim().Replace(" ", "").ToLowerInvariant();

    private static List<string> ParseCsvLine(string line)
    {
        var result = new List<string>();
        var value = new StringBuilder();
        var quoted = false;
        for (var i = 0; i < line.Length; i++)
        {
            var c = line[i];
            if (c == '"' && quoted && i + 1 < line.Length && line[i + 1] == '"')
            { value.Append('"'); i++; }
            else if (c == '"') quoted = !quoted;
            else if (c == ',' && !quoted)
            { result.Add(value.ToString()); value.Clear(); }
            else value.Append(c);
        }
        result.Add(value.ToString());
        return result;
    }
}
