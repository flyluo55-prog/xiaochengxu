namespace HospitalPatient.Api.Booking;

public sealed class ScheduleGenerationHostedService(IServiceScopeFactory scopeFactory, ILogger<ScheduleGenerationHostedService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                scope.ServiceProvider.GetRequiredService<DepartmentScheduleService>().EnsureGenerated();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "生成未来7天科室排班失败。");
            }
            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        }
    }
}
