using HospitalPatient.Application.Integrations;

namespace HospitalPatient.Integrations.HIS;

public sealed class MockHisAdapter : IHisAdapter
{
    private static readonly IReadOnlyList<DepartmentDto> Departments =
    [
        new("cardiology", "心血管内科", "门诊楼 3F", "冠心病、高血压、心律失常等心血管疾病诊疗"),
        new("neurology", "神经内科", "门诊楼 3F", "脑血管病、头痛、眩晕等神经系统疾病诊疗"),
        new("respiratory", "呼吸与危重症医学科", "门诊楼 2F", "呼吸系统常见病及危重症诊疗"),
        new("orthopedics", "骨科", "门诊楼 4F", "骨关节、脊柱及创伤疾病诊疗")
    ];

    private static readonly IReadOnlyList<DoctorDto> Doctors =
    [
        new("doc-001", "cardiology", "王建华", "主任医师", "冠心病、高血压、心律失常、心力衰竭", null),
        new("doc-002", "cardiology", "李敏", "副主任医师", "高血压、心律失常、心血管慢病管理", null),
        new("doc-003", "neurology", "周宁", "主任医师", "脑卒中、眩晕、头痛、睡眠障碍", null),
        new("doc-004", "respiratory", "陈晓", "副主任医师", "慢阻肺、哮喘、肺部感染", null),
        new("doc-005", "orthopedics", "赵峰", "主任医师", "脊柱、关节、骨质疏松", null)
    ];

    public Task<IReadOnlyList<DepartmentDto>> GetDepartmentsAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(Departments);

    public Task<IReadOnlyList<DoctorDto>> GetDoctorsAsync(
        string? departmentId,
        CancellationToken cancellationToken = default)
    {
        var result = string.IsNullOrWhiteSpace(departmentId)
            ? Doctors
            : Doctors.Where(x => x.DepartmentId == departmentId).ToArray();

        return Task.FromResult<IReadOnlyList<DoctorDto>>(result);
    }

    public Task<IReadOnlyList<ScheduleDto>> GetSchedulesAsync(
        string doctorId,
        DateOnly? date,
        CancellationToken cancellationToken = default)
    {
        var firstDay = date ?? DateOnly.FromDateTime(DateTime.Today);

        IReadOnlyList<ScheduleDto> result =
        [
            new($"{doctorId}-{firstDay:yyyyMMdd}-am", doctorId, firstDay, "上午", new(8, 0), new(11, 30), 8, 35m, "Available"),
            new($"{doctorId}-{firstDay:yyyyMMdd}-pm", doctorId, firstDay, "下午", new(14, 0), new(17, 0), 3, 35m, "Available"),
            new($"{doctorId}-{firstDay.AddDays(1):yyyyMMdd}-am", doctorId, firstDay.AddDays(1), "上午", new(8, 0), new(11, 30), 12, 35m, "Available")
        ];

        return Task.FromResult(result);
    }
}
