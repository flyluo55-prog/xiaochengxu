using System.Security.Cryptography;

namespace HospitalPatient.Api.Booking;

public static class AdminScheduleEndpoints
{
    public static IEndpointRouteBuilder MapAdminScheduleEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/admin").WithTags("后台排班管理");
        group.MapGet("/schedule-rules", (HttpRequest request, IConfiguration config, DepartmentScheduleService service) =>
        {
            if (!Authorized(request, config)) return Results.Unauthorized();
            return Results.Ok(new { success = true, data = service.GetRules() });
        });
        group.MapPut("/schedule-rules", (HttpRequest request, IConfiguration config,
            SaveDepartmentScheduleRulesRequest body, DepartmentScheduleService service) =>
        {
            if (!Authorized(request, config)) return Results.Unauthorized();
            try
            {
                service.SaveRules(body.Rules);
                return Results.Ok(new { success = true, message = "每周科室排班规则已保存，未来7天排班已刷新。" });
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { success = false, message = ex.Message });
            }
        });
        return app;
    }

    private static bool Authorized(HttpRequest request, IConfiguration config)
    {
        var expected = config["Admin:ApiKey"];
        var supplied = request.Headers["X-Admin-Key"].ToString();
        if (string.IsNullOrWhiteSpace(expected) || string.IsNullOrWhiteSpace(supplied)) return false;
        return CryptographicOperations.FixedTimeEquals(
            System.Text.Encoding.UTF8.GetBytes(expected),
            System.Text.Encoding.UTF8.GetBytes(supplied));
    }
}
