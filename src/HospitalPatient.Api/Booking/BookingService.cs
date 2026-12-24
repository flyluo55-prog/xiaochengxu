using HospitalPatient.Api.Infrastructure;
using SqlSugar;

namespace HospitalPatient.Api.Booking;

public sealed class BookingService(ISqlSugarClient db, DepartmentScheduleService departmentSchedules)
{
    public IReadOnlyList<DepartmentDto> GetDepartments()
        => db.Queryable<DepartmentEntity>().Where(x => x.IsActive)
            .OrderBy(x => x.Name).ToList()
            .Select(x => new DepartmentDto(x.Id, x.Name, x.Location, x.Summary)).ToList();

    public IReadOnlyList<DoctorDto> GetDoctors(string? departmentId)
    {
        var query = db.Queryable<DoctorEntity>().Where(x => x.IsActive);
        if (!string.IsNullOrWhiteSpace(departmentId)) query = query.Where(x => x.DepartmentId == departmentId);
        return query.OrderBy(x => x.Name).ToList()
            .Select(x => new DoctorDto(x.Id, x.DepartmentId, x.Name, x.Title, x.Specialty, x.AvatarUrl)).ToList();
    }

    public IReadOnlyList<ScheduleDto> GetSchedules(string departmentId, DateTime? date)
        => departmentSchedules.GetSchedules(departmentId, date);

    public (bool Success, string Code, string Message, AppointmentDto? Data) Create(CreateAppointmentRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.PatientId) || request.PatientId.Length > 36
            || string.IsNullOrWhiteSpace(request.ScheduleId)
            || string.IsNullOrWhiteSpace(request.PatientName) || request.PatientName.Trim().Length > 30)
            return (false, "VALIDATION_ERROR", "患者标识、姓名和排班不能为空；姓名最多 30 个字符。", null);

        db.Ado.BeginTran();
        try
        {
            var patientId = request.PatientId.Trim();
            var patient = db.Queryable<PatientEntity>().First(x => x.Id == patientId);
            if (patient is null || !patient.IsActive)
            {
                db.Ado.RollbackTran();
                return (false, "PATIENT_NOT_FOUND", "患者档案不存在，请重新输入手机号。", null);
            }
            var patientName = request.PatientName.Trim();
            patient.PatientName = patientName;
            patient.UpdatedAtUtc = DateTime.UtcNow;
            db.Updateable(patient).ExecuteCommand();

            if (db.Queryable<AppointmentEntity>().Any(x =>
                x.PatientId == patientId && x.ScheduleId == request.ScheduleId && x.ActiveKey == "ACTIVE"))
            {
                db.Ado.RollbackTran();
                return (false, "DUPLICATE_BOOKING", "您已预约该科室该时段，请勿重复提交。", null);
            }

            var affected = db.Updateable<ScheduleEntity>()
                .SetColumns(x => new ScheduleEntity { BookedCount = x.BookedCount + 1 })
                .Where(x => x.Id == request.ScheduleId && x.Status == "Available"
                    && x.DoctorId == null && x.VisitDate >= DateTime.Today
                    && x.VisitDate <= DateTime.Today.AddDays(6))
                .ExecuteCommand();
            if (affected == 0)
            {
                db.Ado.RollbackTran();
                return (false, "SCHEDULE_UNAVAILABLE", "该科室时段已停诊或不在可预约日期范围内，请重新选择。", null);
            }

            var schedule = db.Queryable<ScheduleEntity>().Single(x => x.Id == request.ScheduleId);
            var department = db.Queryable<DepartmentEntity>().Single(x => x.Id == schedule.DepartmentId);
            var appointment = new AppointmentEntity
            {
                Id = Guid.NewGuid().ToString("N"),
                AppointmentNo = $"AP{DateTime.UtcNow:yyyyMMddHHmmss}{Random.Shared.Next(1000, 9999)}",
                PatientId = patientId,
                PatientName = patientName,
                ScheduleId = schedule.Id,
                Status = "Confirmed",
                ActiveKey = "ACTIVE",
                CreatedAtUtc = DateTime.UtcNow
            };
            db.Insertable(appointment).ExecuteCommand();
            db.Ado.CommitTran();
            return (true, "OK", "预约成功。", ToDto(appointment, schedule, department));
        }
        catch
        {
            db.Ado.RollbackTran();
            throw;
        }
    }

    public IReadOnlyList<AppointmentDto> GetAppointments(string patientId)
    {
        var appointments = db.Queryable<AppointmentEntity>().Where(x => x.PatientId == patientId)
            .OrderBy(x => x.CreatedAtUtc, OrderByType.Desc).ToList();
        var result = new List<AppointmentDto>();
        foreach (var appointment in appointments)
        {
            var schedule = db.Queryable<ScheduleEntity>().Single(x => x.Id == appointment.ScheduleId);
            DepartmentEntity? department = null;
            if (!string.IsNullOrWhiteSpace(schedule.DepartmentId))
                department = db.Queryable<DepartmentEntity>().Single(x => x.Id == schedule.DepartmentId);
            if (department is null && !string.IsNullOrWhiteSpace(schedule.DoctorId))
            {
                var doctor = db.Queryable<DoctorEntity>().Single(x => x.Id == schedule.DoctorId);
                if (doctor is not null) department = db.Queryable<DepartmentEntity>().Single(x => x.Id == doctor.DepartmentId);
            }
            if (department is not null) result.Add(ToDto(appointment, schedule, department));
        }
        return result;
    }

    public (bool Success, string Code, string Message) Cancel(string appointmentId, string patientId)
    {
        db.Ado.BeginTran();
        try
        {
            var appointment = db.Queryable<AppointmentEntity>()
                .First(x => x.Id == appointmentId && x.PatientId == patientId && x.Status == "Confirmed");
            if (appointment is null)
            {
                db.Ado.RollbackTran();
                return (false, "NOT_FOUND", "预约不存在或当前状态不可取消。");
            }
            var affected = db.Updateable<AppointmentEntity>()
                .SetColumns(x => new AppointmentEntity { Status = "Cancelled", ActiveKey = null, CancelledAtUtc = DateTime.UtcNow })
                .Where(x => x.Id == appointmentId && x.PatientId == patientId && x.Status == "Confirmed")
                .ExecuteCommand();
            if (affected == 0)
            {
                db.Ado.RollbackTran();
                return (false, "ALREADY_PROCESSED", "预约状态已变化，请刷新后重试。");
            }
            db.Updateable<ScheduleEntity>()
                .SetColumns(x => new ScheduleEntity { BookedCount = x.BookedCount - 1 })
                .Where(x => x.Id == appointment.ScheduleId && x.BookedCount > 0)
                .ExecuteCommand();
            db.Ado.CommitTran();
            return (true, "OK", "预约已取消。");
        }
        catch { db.Ado.RollbackTran(); throw; }
    }

    private static AppointmentDto ToDto(AppointmentEntity appointment, ScheduleEntity schedule, DepartmentEntity department)
        => new(appointment.Id, appointment.AppointmentNo, appointment.PatientId, appointment.PatientName,
            department.Name, schedule.DoctorId is null ? "不指定" : "历史医生排班",
            schedule.VisitDate.ToString("yyyy-MM-dd"),
            schedule.Period + " " + schedule.StartTime.ToString(@"hh\:mm") + "-" + schedule.EndTime.ToString(@"hh\:mm"),
            department.Location ?? string.Empty, schedule.Fee, appointment.Status, appointment.CreatedAtUtc);
}
