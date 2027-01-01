using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using ScreenTimeAlert.Api.Services;

namespace ScreenTimeAlert.Tests;

public class ScreenTimeServiceTests
{
    // FakeTimeProvider's local time zone is UTC.
    private readonly FakeTimeProvider _time = new(new DateTimeOffset(2026, 1, 1, 9, 0, 0, TimeSpan.Zero));
    private readonly ScreenTimeService _service;

    public ScreenTimeServiceTests() =>
        _service = new ScreenTimeService(
            _time, Options.Create(new ScreenTimeOptions()), NullLogger<ScreenTimeService>.Instance);

    [Fact]
    public void Alerts_only_after_more_than_one_hour()
    {
        _service.Start("alice");
        _time.Advance(TimeSpan.FromHours(1));
        Assert.Empty(_service.GetAlerts("alice"));

        _time.Advance(TimeSpan.FromSeconds(1));
        Assert.Single(_service.GetAlerts("alice"));
        Assert.True(_service.GetStatus("alice").LimitExceeded);
    }

    [Fact]
    public void Adds_sessions_together_and_ignores_time_between_them()
    {
        _service.Start("alice");
        _time.Advance(TimeSpan.FromMinutes(40));
        _service.Stop("alice");
        _time.Advance(TimeSpan.FromHours(3));
        Assert.Equal(40, _service.GetStatus("alice").MinutesToday);

        _service.Start("alice");
        _time.Advance(TimeSpan.FromMinutes(21));
        Assert.Equal(61, _service.Stop("alice")!.MinutesToday);
        Assert.Single(_service.GetAlerts("alice"));
    }

    [Fact]
    public void Alerts_once_per_day()
    {
        _service.Start("alice");
        for (var i = 0; i < 5; i++)
        {
            _time.Advance(TimeSpan.FromHours(1));
            _service.CheckAll();
        }

        Assert.Single(_service.GetAlerts("alice"));
    }

    [Fact]
    public void Midnight_resets_the_total_and_allows_a_new_alert()
    {
        _time.Advance(TimeSpan.FromHours(13)); // 22:00
        _service.Start("alice");
        _time.Advance(TimeSpan.FromMinutes(90)); // 23:30
        _service.CheckAll();
        _time.Advance(TimeSpan.FromMinutes(50)); // 00:20
        Assert.Equal(20, _service.GetStatus("alice").MinutesToday);
        Assert.Single(_service.GetAlerts("alice"));

        _time.Advance(TimeSpan.FromMinutes(41)); // 01:01
        Assert.Equal(2, _service.GetAlerts("alice").Count);
    }

    [Fact]
    public void Users_are_tracked_separately()
    {
        _service.Start("alice");
        _time.Advance(TimeSpan.FromHours(2));
        _service.Start("bob");

        Assert.Single(_service.GetAlerts("alice"));
        Assert.Empty(_service.GetAlerts("bob"));
    }
}
