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
            var result = service.Login(request.IdentityNo);
            return result.Success
                ? Results.Ok(new { success = true, message = result.Message, data = result.Data })
                : Results.BadRequest(new { success = false, code = "INVALID_IDENTITY_NO", message = result.Message });
        })
        .WithTags("患者身份")
        .RequireRateLimiting("patient-login");

        return app;
    }
}
