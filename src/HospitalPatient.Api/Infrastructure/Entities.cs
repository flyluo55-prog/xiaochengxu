using SqlSugar;

namespace HospitalPatient.Api.Infrastructure;

[SugarTable("departments")]
public sealed class DepartmentEntity
{
    [SugarColumn(ColumnName = "id", IsPrimaryKey = true, Length = 40)]
    public string Id { get; set; } = string.Empty;
    [SugarColumn(ColumnName = "name", Length = 100, IsNullable = false)]
    public string Name { get; set; } = string.Empty;
    [SugarColumn(ColumnName = "location", Length = 120, IsNullable = true)]
    public string? Location { get; set; }
    [SugarColumn(ColumnName = "summary", Length = 500, IsNullable = true)]
    public string? Summary { get; set; }
    [SugarColumn(ColumnName = "is_active")]
    public bool IsActive { get; set; }
}

[SugarTable("doctors")]
public sealed class DoctorEntity
{
    [SugarColumn(ColumnName = "id", IsPrimaryKey = true, Length = 40)]
    public string Id { get; set; } = string.Empty;
    [SugarColumn(ColumnName = "department_id", Length = 40)]
    public string DepartmentId { get; set; } = string.Empty;
    [SugarColumn(ColumnName = "name", Length = 80)]
    public string Name { get; set; } = string.Empty;
    [SugarColumn(ColumnName = "title", Length = 80)]
    public string Title { get; set; } = string.Empty;
    [SugarColumn(ColumnName = "specialty", Length = 500, IsNullable = true)]
    public string? Specialty { get; set; }
    [SugarColumn(ColumnName = "avatar_url", Length = 500, IsNullable = true)]
    public string? AvatarUrl { get; set; }
    [SugarColumn(ColumnName = "is_active")]
    public bool IsActive { get; set; }
}

[SugarTable("doctor_schedules")]
public sealed class ScheduleEntity
{
    [SugarColumn(ColumnName = "id", IsPrimaryKey = true, Length = 40)]
    public string Id { get; set; } = string.Empty;
    [SugarColumn(ColumnName = "doctor_id", Length = 40, IsNullable = true)]
    public string? DoctorId { get; set; }
    [SugarColumn(ColumnName = "department_id", Length = 40, IsNullable = true)]
    public string? DepartmentId { get; set; }
    [SugarColumn(ColumnName = "schedule_key", Length = 120, IsNullable = true)]
    public string? ScheduleKey { get; set; }
    [SugarColumn(ColumnName = "visit_date", ColumnDataType = "date")]
    public DateTime VisitDate { get; set; }
    [SugarColumn(ColumnName = "period", Length = 20)]
    public string Period { get; set; } = string.Empty;
    [SugarColumn(ColumnName = "start_time", ColumnDataType = "time")]
    public TimeSpan StartTime { get; set; }
    [SugarColumn(ColumnName = "end_time", ColumnDataType = "time")]
    public TimeSpan EndTime { get; set; }
    [SugarColumn(ColumnName = "total_slots")]
    public int TotalSlots { get; set; }
    [SugarColumn(ColumnName = "booked_count")]
    public int BookedCount { get; set; }
    [SugarColumn(ColumnName = "fee", ColumnDataType = "decimal(10,2)")]
    public decimal Fee { get; set; }
    [SugarColumn(ColumnName = "status", Length = 24)]
    public string Status { get; set; } = "Available";
}

[SugarTable("appointments")]
public sealed class AppointmentEntity
{
    [SugarColumn(ColumnName = "id", IsPrimaryKey = true, Length = 40)]
    public string Id { get; set; } = string.Empty;
    [SugarColumn(ColumnName = "appointment_no", Length = 40)]
    public string AppointmentNo { get; set; } = string.Empty;
    [SugarColumn(ColumnName = "patient_id", Length = 80)]
    public string PatientId { get; set; } = string.Empty;
    [SugarColumn(ColumnName = "patient_name", Length = 80)]
    public string PatientName { get; set; } = string.Empty;
    [SugarColumn(ColumnName = "schedule_id", Length = 40)]
    public string ScheduleId { get; set; } = string.Empty;
    [SugarColumn(ColumnName = "status", Length = 24)]
    public string Status { get; set; } = "Confirmed";
    [SugarColumn(ColumnName = "active_key", Length = 16, IsNullable = true)]
    public string? ActiveKey { get; set; } = "ACTIVE";
    [SugarColumn(ColumnName = "created_at_utc")]
    public DateTime CreatedAtUtc { get; set; }
    [SugarColumn(ColumnName = "cancelled_at_utc", IsNullable = true)]
    public DateTime? CancelledAtUtc { get; set; }
}

[SugarTable("patients")]
public sealed class PatientEntity
{
    [SugarColumn(ColumnName = "id", IsPrimaryKey = true, Length = 36)]
    public string Id { get; set; } = string.Empty;
    [SugarColumn(ColumnName = "phone_number", Length = 20, IsNullable = true)]
    public string? PhoneNumber { get; set; }
    [SugarColumn(ColumnName = "patient_name", Length = 80, IsNullable = true)]
    public string? PatientName { get; set; }
    [SugarColumn(ColumnName = "created_at_utc", IsNullable = false)]
    public DateTime CreatedAtUtc { get; set; }
    [SugarColumn(ColumnName = "updated_at_utc", IsNullable = false)]
    public DateTime UpdatedAtUtc { get; set; }
    [SugarColumn(ColumnName = "is_active", IsNullable = false)]
    public bool IsActive { get; set; } = true;
}

[SugarTable("department_schedule_rules")]
public sealed class DepartmentScheduleRuleEntity
{
    [SugarColumn(ColumnName = "id", IsPrimaryKey = true, Length = 40)]
    public string Id { get; set; } = string.Empty;
    [SugarColumn(ColumnName = "department_id", Length = 40)]
    public string DepartmentId { get; set; } = string.Empty;
    [SugarColumn(ColumnName = "week_day")]
    public int WeekDay { get; set; }
    [SugarColumn(ColumnName = "period", Length = 20)]
    public string Period { get; set; } = string.Empty;
    [SugarColumn(ColumnName = "start_time", ColumnDataType = "time")]
    public TimeSpan StartTime { get; set; }
    [SugarColumn(ColumnName = "end_time", ColumnDataType = "time")]
    public TimeSpan EndTime { get; set; }
    [SugarColumn(ColumnName = "is_active")]
    public bool IsActive { get; set; }
}
