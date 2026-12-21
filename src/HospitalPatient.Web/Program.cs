using System.Diagnostics;
using HospitalPatient.Application.Integrations;
using HospitalPatient.Integrations.HIS;
using HospitalPatient.Web.Components;
using HospitalPatient.Web.Booking;
using HospitalPatient.Infrastructure.Booking;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();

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
    currentPatient = new
    {
        id = "mock-patient-001",
        name = "张三",
        maskedIdCard = "3201********1234",
        relation = "本人"
    },
    todayAppointment = new
    {
        hasAppointment = true,
        department = "心血管内科",
        doctor = "王主任",
        visitTime = "09:30",
        queueNumber = "A027",
        currentNumber = "A023"
    },
    counters = new
    {
        unpaid = 0,
        newReports = 1
    },
    quickServices = new[]
    {
        new { key = "registration", title = "预约挂号" },
        new { key = "payment", title = "门急诊缴费" },
        new { key = "reports", title = "报告查询" },
        new { key = "records", title = "门诊病历" },
        new { key = "invoice", title = "电子票据" },
        new { key = "physical-exam", title = "体检服务" },
        new { key = "departments", title = "科室" },
        new { key = "experts", title = "专家" }
    }
}, context));

patientApi.MapGet("/departments", async (
    IHisAdapter hisAdapter,
    HttpContext context,
    CancellationToken cancellationToken) =>
{
    var data = await hisAdapter.GetDepartmentsAsync(cancellationToken);
    return ApiOk(data, context);
});

patientApi.MapGet("/doctors", async (
    string? departmentId,
    IHisAdapter hisAdapter,
    HttpContext context,
    CancellationToken cancellationToken) =>
{
    var data = await hisAdapter.GetDoctorsAsync(departmentId, cancellationToken);
    return ApiOk(data, context);
});

patientApi.MapGet("/schedules", async (
    string doctorId,
    DateOnly? date,
    IHisAdapter hisAdapter,
    HttpContext context,
    CancellationToken cancellationToken) =>
{
    var data = await hisAdapter.GetSchedulesAsync(doctorId, date, cancellationToken);
    return ApiOk(data, context);
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

static IResult ApiOk<T>(T data, HttpContext context)
{
    var traceId = Activity.Current?.Id ?? context.TraceIdentifier;

    return Results.Ok(new
    {
        success = true,
        code = "OK",
        message = string.Empty,
        data,
        traceId
    });
}
