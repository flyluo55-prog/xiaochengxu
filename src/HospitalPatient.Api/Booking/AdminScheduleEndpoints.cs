using System.Security.Cryptography;

namespace HospitalPatient.Api.Booking;

public static class AdminScheduleEndpoints
{
    public static IEndpointRouteBuilder MapAdminScheduleEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/admin").WithTags("后台排班管理");

        group.MapGet("/schedules", (HttpRequest request, IConfiguration config,
            DateTime? from, DateTime? to, string? departmentId, ScheduleImportService service) =>
        {
            if (!Authorized(request, config)) return Results.Unauthorized();
            return Results.Ok(new { success = true, data = service.GetSchedules(from, to, departmentId) });
        });

        group.MapPost("/schedules/import/preview", async (HttpRequest request, IConfiguration config,
            ScheduleImportService service, CancellationToken cancellationToken) =>
        {
            if (!Authorized(request, config)) return Results.Unauthorized();
            if (!request.HasFormContentType) return Results.BadRequest(new { message = "请上传 Excel 或 CSV 文件。" });
            var form = await request.ReadFormAsync(cancellationToken);
            var file = form.Files.GetFile("file");
            if (file is null || file.Length == 0)
                return Results.BadRequest(new { message = "请选择需要导入的文件。" });
            if (file.Length > 10 * 1024 * 1024)
                return Results.BadRequest(new { message = "文件不能超过 10 MB。" });

            try
            {
                await using var stream = file.OpenReadStream();
                using var memory = new MemoryStream();
                await stream.CopyToAsync(memory, cancellationToken);
                var result = service.Preview(memory.ToArray(), Path.GetExtension(file.FileName));
                return Results.Ok(new { success = true, data = result });
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception) when (!cancellationToken.IsCancellationRequested)
            {
                return Results.BadRequest(new { success = false, message = "文件无法解析，请检查文件格式并使用系统模板。" });
            }
        });

        group.MapPost("/schedules/import/commit", (HttpRequest request, IConfiguration config,
            ScheduleImportCommitRequest body, ScheduleImportService service) =>
        {
            if (!Authorized(request, config)) return Results.Unauthorized();
            try
            {
                var result = service.Commit(body.Rows);
                return Results.Ok(new { success = true, data = result, message = $"成功导入 {result.ImportedCount} 条排班。" });
            }
            catch (InvalidOperationException ex)
            {
                return Results.Conflict(new { success = false, message = ex.Message });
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
