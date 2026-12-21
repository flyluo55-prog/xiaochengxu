namespace HospitalPatient.Application.Integrations;

public interface IHisAdapter
{
    Task<IReadOnlyList<DepartmentDto>> GetDepartmentsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DoctorDto>> GetDoctorsAsync(
        string? departmentId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ScheduleDto>> GetSchedulesAsync(
        string doctorId,
        DateOnly? date,
        CancellationToken cancellationToken = default);
}

public sealed record DepartmentDto(
    string Id,
    string Name,
    string? Location,
    string? Summary);

public sealed record DoctorDto(
    string Id,
    string DepartmentId,
    string Name,
    string Title,
    string Specialty,
    string? AvatarUrl);

public sealed record ScheduleDto(
    string Id,
    string DoctorId,
    DateOnly Date,
    string Period,
    TimeOnly StartTime,
    TimeOnly EndTime,
    int Remaining,
    decimal Fee,
    string Status);
