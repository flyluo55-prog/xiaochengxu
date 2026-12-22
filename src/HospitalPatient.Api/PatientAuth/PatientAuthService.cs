using System.Security.Cryptography;
using System.Text;
using HospitalPatient.Api.Infrastructure;
using SqlSugar;

namespace HospitalPatient.Api.PatientAuth;

public sealed record PatientLoginRequest(string IdentityNo);
public sealed record PatientLoginDto(
    string PatientId, string MaskedIdentityNo, string? PatientName,
    int Gender, string BirthDate, bool IsFirstRegistration);

public sealed class PatientAuthService(ISqlSugarClient db, IConfiguration configuration)
{
    private static readonly int[] Weights = [7, 9, 10, 5, 8, 4, 2, 1, 6, 3, 7, 9, 10, 5, 8, 4, 2];
    private const string CheckCodes = "10X98765432";

    public (bool Success, string Message, PatientLoginDto? Data) Login(string? identityNo)
    {
        var normalized = (identityNo ?? string.Empty).Trim().ToUpperInvariant();
        if (!IsValidIdentityNo(normalized))
            return (false, "身份证号码格式或校验位不正确。", null);

        var secret = configuration["PatientIdentity:HashKey"];
        if (string.IsNullOrWhiteSpace(secret) || Encoding.UTF8.GetByteCount(secret) < 32)
            throw new InvalidOperationException("请配置 PatientIdentity:HashKey，长度至少 32 个字节。");

        var hash = Convert.ToHexString(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(normalized)));
        var patient = db.Queryable<PatientEntity>().First(x => x.IdentityNoHash == hash);
        var firstRegistration = false;

        if (patient is null)
        {
            var birthDate = DateTime.ParseExact(normalized.Substring(6, 8), "yyyyMMdd",
                System.Globalization.CultureInfo.InvariantCulture);
            patient = new PatientEntity
            {
                Id = Guid.NewGuid().ToString("N"),
                IdentityNoHash = hash,
                IdentityNoMasked = Mask(normalized),
                Gender = ((normalized[16] - '0') % 2 == 1) ? 1 : 2,
                BirthDate = birthDate,
                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow
            };

            try
            {
                db.Insertable(patient).ExecuteCommand();
                firstRegistration = true;
            }
            catch
            {
                // Concurrent first logins may race on the unique HMAC index.
                patient = db.Queryable<PatientEntity>().First(x => x.IdentityNoHash == hash);
                if (patient is null) throw;
            }
        }

        return (true, "识别成功。当前为开发阶段的身份证号识别，不代表本人身份已核验。",
            new PatientLoginDto(patient.Id, patient.IdentityNoMasked, patient.PatientName,
                patient.Gender, patient.BirthDate.ToString("yyyy-MM-dd"), firstRegistration));
    }

    public static bool IsValidIdentityNo(string value)
    {
        if (value.Length != 18 || !value[..17].All(char.IsAsciiDigit)) return false;
        if (!(char.IsAsciiDigit(value[17]) || value[17] == 'X')) return false;
        if (!DateTime.TryParseExact(value.Substring(6, 8), "yyyyMMdd",
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None, out var birthDate)) return false;
        if (birthDate.Date > DateTime.Today || birthDate.Year < 1900) return false;
        var sum = 0;
        for (var i = 0; i < 17; i++) sum += (value[i] - '0') * Weights[i];
        return CheckCodes[sum % 11] == value[17];
    }

    private static string Mask(string value) => value[..3] + "***********" + value[^4..];
}
