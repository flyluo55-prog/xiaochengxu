using HospitalPatient.Api.Booking;
using HospitalPatient.Api.Infrastructure;
using HospitalPatient.Api.PatientAuth;
using SqlSugar;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("MySql")
    ?? throw new InvalidOperationException("ConnectionStrings:MySql 未配置。");

builder.Services.AddSingleton<ISqlSugarClient>(_ => new SqlSugarScope(new ConnectionConfig
{
    ConnectionString = connectionString,
    DbType = SqlSugar.DbType.MySql,
    IsAutoCloseConnection = true,
    InitKeyType = InitKeyType.Attribute
}));

builder.Services.AddScoped<BookingService>();
builder.Services.AddScoped<DepartmentScheduleService>();
builder.Services.AddHostedService<ScheduleGenerationHostedService>();
builder.Services.AddScoped<PatientAuthService>();
builder.Services.AddPatientLoginRateLimit();
builder.Services.AddScoped<ScheduleImportService>();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddPolicy("PatientMiniApp", policy =>
    policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddHealthChecks();
builder.Services.AddOpenApi();
var app = builder.Build();
app.UseCors("PatientMiniApp");
app.UseRateLimiter();
app.MapHealthChecks("/health");
app.MapOpenApi();
app.MapPatientAuthEndpoints();
app.MapBookingEndpoints();
app.MapAdminScheduleEndpoints();
app.MapGet("/", () => Results.Ok(new { name = "HospitalPatient.Api", version = "1.4.0", database = "MySQL", orm = "SqlSugar" }));
app.Run();
