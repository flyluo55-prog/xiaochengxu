using System.Diagnostics;
using HospitalPatient.Application.Integrations;
using HospitalPatient.Integrations.HIS;
using HospitalPatient.Web.Components;
using HospitalPatient.Web.Booking;
using HospitalPatient.Infrastructure.Booking;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddHealthChecks();

var mysqlConnection = builder.Configuration.GetConnectionString("MySql")
    ?? throw new InvalidOperationException("ConnectionStrings:MySql is not configured.");
builder.Services.AddDbContext<BookingDbContext>(options =>
    options.UseMySql(mysqlConnection, new MySqlServerVersion(new Version(8, 0, 36))));
builder.Services.AddScoped<BookingService>();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddPolicy("PatientMiniApp", policy =>
    policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddSingleton<IHisAdapter, MockHisAdapter>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseCors("PatientMiniApp");
app.UseAntiforgery();
app.MapStaticAssets();
app.MapHealthChecks("/health");
app.MapBookingEndpoints();

var patientApi = app.MapGroup("/api/v1");
patientApi.MapGet("/home", (HttpContext context) => ApiOk(new
{
    currentPatient = new { id = "mock-patient-001", name = "张三", maskedIdCard = "3201********1234", relation = "本人" },
    todayAppointment = new { hasAppointment = false },
    counters = new { unpaid = 0, newReports = 0 },
    quickServices = new[] { new { key = "registration", title = "预约挂号" } }
}, context));

patientApi.MapGet("/departments", async (IHisAdapter adapter, HttpContext context, CancellationToken ct) =>
    ApiOk(await adapter.GetDepartmentsAsync(ct), context));
patientApi.MapGet("/doctors", async (string? departmentId, IHisAdapter adapter, HttpContext context, CancellationToken ct) =>
    ApiOk(await adapter.GetDoctorsAsync(departmentId, ct), context));
patientApi.MapGet("/schedules", async (string doctorId, DateOnly? date, IHisAdapter adapter, HttpContext context, CancellationToken ct) =>
    ApiOk(await adapter.GetSchedulesAsync(doctorId, date, ct), context));

app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();

static IResult ApiOk<T>(T data, HttpContext context)
{
    var traceId = Activity.Current?.Id ?? context.TraceIdentifier;
    return Results.Ok(new { success = true, code = "OK", message = string.Empty, data, traceId });
}
