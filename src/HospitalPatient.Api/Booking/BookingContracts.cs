namespace HospitalPatient.Api.Booking;

public sealed record DepartmentDto(string Id, string Name, string? Location, string? Summary);
public sealed record DoctorDto(string Id, string DepartmentId, string Name, string Title, string? Specialty, string? AvatarUrl);
public sealed record ScheduleDto(string Id, string DoctorId, string Date, string Period, string Time, decimal Fee, int Remaining, string Status);
public sealed record CreateAppointmentRequest(string PatientId, string PatientName, string ScheduleId);
public sealed record AppointmentDto(
    string Id,
    string AppointmentNo,
    string PatientId,
    string PatientName,
    string Department,
    string Doctor,
    string VisitDate,
    string VisitTime,
    string Location,
    decimal Fee,
    string Status,
    DateTime CreatedAtUtc);
public sealed record ApiError(string Code, string Message);
