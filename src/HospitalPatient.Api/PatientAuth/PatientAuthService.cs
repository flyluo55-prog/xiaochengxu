using System.Text.RegularExpressions;
using HospitalPatient.Api.Infrastructure;
using SqlSugar;

namespace HospitalPatient.Api.PatientAuth;

public sealed record PatientLoginRequest(string PhoneNumber);
public sealed record PatientLoginDto(
    string PatientId, string MaskedPhoneNumber, string? PatientName, bool IsFirstRegistration);
public sealed record SendSmsCodeRequest(string PhoneNumber);
public sealed record VerifySmsCodeRequest(string PhoneNumber, string Code);

public sealed class PatientAuthService(ISqlSugarClient db)
{
    private static readonly Regex PhonePattern = new(@"^1[3-9]\\d{9}$", RegexOptions.Compiled);

    public (bool Success, string Message, PatientLoginDto? Data) Login(string? phoneNumber)
    {
        var phone = (phoneNumber ?? string.Empty).Trim();
        if (!PhonePattern.IsMatch(phone))
            return (false, "请输入有效的11位中国大陆手机号码。", null);

        var patient = db.Queryable<PatientEntity>().First(x => x.PhoneNumber == phone);
        var firstRegistration = false;
        if (patient is null)
        {
            patient = new PatientEntity
            {
                Id = Guid.NewGuid().ToString("N"),
                PhoneNumber = phone,
                PatientName = null,
                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow,
                IsActive = true
            };
            try
            {
                db.Insertable(patient).ExecuteCommand();
                firstRegistration = true;
            }
            catch
            {
                // Concurrent first logins may race on the unique phone index.
                patient = db.Queryable<PatientEntity>().First(x => x.PhoneNumber == phone);
                if (patient is null) throw;
            }
        }

        if (!patient.IsActive)
            return (false, "该患者档案已停用，请联系医院工作人员。", null);

        return (true, firstRegistration ? "患者档案已自动创建。当前为开发阶段手机号识别，尚未验证号码归属。" : "识别成功。当前为开发阶段手机号识别，尚未验证号码归属。",
            new PatientLoginDto(patient.Id, MaskPhone(phone), patient.PatientName, firstRegistration));
    }

    public static bool IsValidPhoneNumber(string? phoneNumber)
        => !string.IsNullOrWhiteSpace(phoneNumber) && PhonePattern.IsMatch(phoneNumber.Trim());

    private static string MaskPhone(string phone)
        => phone.Length == 11 ? phone[..3] + "****" + phone[^4..] : string.Empty;
}
