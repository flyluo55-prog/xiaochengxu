namespace HospitalPatient.Api.Booking;

public sealed record ScheduleImportPreviewRow(
    int RowNumber, string DepartmentName, string DoctorName, string VisitDate,
    string Period, string StartTime, string EndTime, int TotalSlots,
    string DoctorId, bool IsValid, IReadOnlyList<string> Errors);

public sealed record ScheduleImportPreviewResult(
    int TotalRows, int ValidRows, int InvalidRows,
    IReadOnlyList<ScheduleImportPreviewRow> Rows);

public sealed record ScheduleImportCommitRow(
    string DoctorId, DateTime VisitDate, string Period,
    TimeSpan StartTime, TimeSpan EndTime, int TotalSlots);

public sealed record ScheduleImportCommitRequest(
    IReadOnlyList<ScheduleImportCommitRow> Rows);

public sealed record ScheduleImportCommitResult(
    int ImportedCount, IReadOnlyList<string> ScheduleIds);

public sealed record AdminScheduleDto(
    string Id, string DepartmentName, string DoctorName, string DoctorTitle,
    DateTime VisitDate, string Period, TimeSpan StartTime, TimeSpan EndTime,
    int TotalSlots, int BookedCount, int RemainingSlots, string Status);
