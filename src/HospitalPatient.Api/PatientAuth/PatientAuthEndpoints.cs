using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace HospitalPatient.Api.PatientAuth;

public static class PatientAuthEndpoints
{
    public static IServiceCollection AddPatientLoginRateLimit(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy("patient-login", context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 10,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0,
                        AutoReplenishment = true
                    }));
        });
        return services;
    }

    public static IEndpointRouteBuilder MapPatientAuthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/patient/auth/login", (PatientLoginRequest request, PatientAuthService service) =>
        {
            var result = service.Login(request.PhoneNumber);
            return result.Success
                ? Results.Ok(new { success = true, message = result.Message, data = result.Data })
                : Results.BadRequest(new { success = false, code = "INVALID_PHONE_NUMBER", message = result.Message });
        })
        .WithTags("患者身份")
        .RequireRateLimiting("patient-login");

        // SMS provider is intentionally not configured in this development phase.
        app.MapPost("/api/v1/patient/auth/sms/send", (SendSmsCodeRequest request) =>
            Results.Json(new { success = false, code = "SMS_NOT_CONFIGURED", message = "短信服务尚未接入，当前开发阶段无需验证码。" },
                statusCode: StatusCodes.Status501NotImplemented))
            .WithTags("患者身份");

        app.MapPost("/api/v1/patient/auth/sms/verify", (VerifySmsCodeRequest request) =>
            Results.Json(new { success = false, code = "SMS_NOT_CONFIGURED", message = "短信服务尚未接入，当前开发阶段使用手机号识别。" },
                statusCode: StatusCodes.Status501NotImplemented))
            .WithTags("患者身份");

        return app;
    }
}
