using HospitalPatient.Api.Booking;
using HospitalPatient.Api.Infrastructure;
using HospitalPatient.Api.PatientAuth;
using SqlSugar;

var builder = WebApplication.CreateBuilder(args);

var local = string.Equals(builder.Configuration["Database:Provider"], "SQLite", StringComparison.OrdinalIgnoreCase);
if (local && !builder.Environment.IsDevelopment())
    throw new InvalidOperationException("SQLite is restricted to Development.");
var connectionString = local
    ? LocalDatabase.ConnectionString(builder.Environment.ContentRootPath)
    : builder.Configuration.GetConnectionString("MySql")
    ?? throw new InvalidOperationException("ConnectionStrings:MySql 未配置。");

builder.Services.AddSingleton<ISqlSugarClient>(_ =>
    new SqlSugarScope(new ConnectionConfig
    {
        ConnectionString = connectionString,
        DbType = local ? SqlSugar.DbType.Sqlite : SqlSugar.DbType.MySql,
        IsAutoCloseConnection = true,
        InitKeyType = InitKeyType.Attribute
    }));

builder.Services.AddScoped<BookingService>();
builder.Services.AddScoped<PatientAuthService>();
builder.Services.AddPatientLoginRateLimit();
builder.Services.AddScoped<ScheduleImportService>();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddPolicy("PatientMiniApp", policy =>
    policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddHealthChecks();
builder.Services.AddOpenApi();

var app = builder.Build();

if (local)
    LocalDatabase.Initialize(app.Services.GetRequiredService<ISqlSugarClient>());

app.UseCors("PatientMiniApp");
app.UseRateLimiter();
app.MapHealthChecks("/health");
app.MapOpenApi();
app.MapPatientAuthEndpoints();
app.MapBookingEndpoints();
app.MapAdminScheduleEndpoints();

app.MapGet("/", () => Results.Ok(new
{
    name = "HospitalPatient.Api",
    version = "1.3.0",
    database = local ? "SQLite" : "MySQL",
    orm = "SqlSugar"
}));

app.Run();
