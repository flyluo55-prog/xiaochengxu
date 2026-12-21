namespace HospitalPatient.Application.Booking;
public sealed record DepartmentListItem(string Id,string Name,string? Location,string? Summary);
public sealed record DoctorListItem(string Id,string DepartmentId,string Name,string Title,string Specialty,string? AvatarUrl);
public sealed record ScheduleListItem(string Id,string DoctorId,string Date,string Period,string Time,decimal Fee,int Remaining,string Status);
public sealed record CreateAppointmentRequest(string PatientId,string ScheduleId);
public sealed record AppointmentListItem(string Id,string AppointmentNo,string PatientId,string Department,string Doctor,string VisitDate,string VisitTime,string Location,decimal Fee,string Status,DateTime CreatedAtUtc);
