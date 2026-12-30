namespace Relaydesk.Worker;

public class StartupLogService : BackgroundService
{
    private readonly ILogger<StartupLogService> _logger;

    public StartupLogService(ILogger<StartupLogService> logger)
    {
        _logger = logger;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Relaydesk worker started");

        return Task.CompletedTask;
    }
}
