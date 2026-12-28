using Microsoft.Extensions.Options;

namespace ScreenTimeAlert.Api.Services;

/// <summary>Checks limits on a timer, so alerts are raised without a client asking.</summary>
public class ScreenTimeMonitor(
    ScreenTimeService screenTime,
    IOptions<ScreenTimeOptions> options,
    TimeProvider timeProvider) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(options.Value.CheckInterval, timeProvider);
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            screenTime.CheckAll();
        }
    }
}
