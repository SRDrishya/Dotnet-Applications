using Microsoft.Extensions.Options;
using ScreenTimeAlert.Api.Models;

namespace ScreenTimeAlert.Api.Services;

/// <summary>
/// Tracks each user's screen time for the current day (server time zone) in memory
/// and raises at most one alert per user per day.
/// </summary>
public class ScreenTimeService(
    TimeProvider timeProvider,
    IOptions<ScreenTimeOptions> options,
    ILogger<ScreenTimeService> logger)
{
    private sealed class UserState
    {
        public DateTime Day;
        public TimeSpan Accumulated;
        public DateTimeOffset? RunningSince;
        public bool AlertedToday;
        public List<ScreenTimeAlertMessage> Alerts { get; } = [];
    }

    private readonly TimeSpan _limit = options.Value.Limit;
    private readonly Dictionary<string, UserState> _users = new(StringComparer.OrdinalIgnoreCase);
    private readonly Lock _lock = new();

    /// <summary>Starts a session. Returns null if one is already running.</summary>
    public ScreenTimeStatus? Start(string userId)
    {
        lock (_lock)
        {
            var now = timeProvider.GetLocalNow();
            if (!_users.TryGetValue(userId, out var user))
            {
                _users[userId] = user = new UserState { Day = now.Date };
            }

            Refresh(userId, user, now);
            if (user.RunningSince is not null)
            {
                return null;
            }

            user.RunningSince = now;
            return ToStatus(userId, user, now);
        }
    }

    /// <summary>Stops the running session. Returns null if none is running.</summary>
    public ScreenTimeStatus? Stop(string userId)
    {
        lock (_lock)
        {
            if (!_users.TryGetValue(userId, out var user) || user.RunningSince is null)
            {
                return null;
            }

            var now = timeProvider.GetLocalNow();
            Refresh(userId, user, now);
            user.Accumulated = Total(user, now);
            user.RunningSince = null;
            return ToStatus(userId, user, now);
        }
    }

    public ScreenTimeStatus GetStatus(string userId)
    {
        lock (_lock)
        {
            var now = timeProvider.GetLocalNow();
            if (!_users.TryGetValue(userId, out var user))
            {
                return ToStatus(userId, new UserState(), now);
            }

            Refresh(userId, user, now);
            return ToStatus(userId, user, now);
        }
    }

    public IReadOnlyList<ScreenTimeAlertMessage> GetAlerts(string userId)
    {
        lock (_lock)
        {
            if (!_users.TryGetValue(userId, out var user))
            {
                return [];
            }

            Refresh(userId, user, timeProvider.GetLocalNow());
            return user.Alerts.ToArray();
        }
    }

    /// <summary>Raises alerts for every user who is now over the limit.</summary>
    public void CheckAll()
    {
        lock (_lock)
        {
            var now = timeProvider.GetLocalNow();
            foreach (var (userId, user) in _users)
            {
                Refresh(userId, user, now);
            }
        }
    }

    private void Refresh(string userId, UserState user, DateTimeOffset now)
    {
        if (user.Day != now.Date)
        {
            // New day: only the part of a running session after midnight counts.
            user.Day = now.Date;
            user.Accumulated = TimeSpan.Zero;
            user.AlertedToday = false;
            if (user.RunningSince is not null)
            {
                user.RunningSince = new DateTimeOffset(
                    now.Date, timeProvider.LocalTimeZone.GetUtcOffset(now.Date));
            }
        }

        if (user.AlertedToday || Total(user, now) <= _limit)
        {
            return;
        }

        user.AlertedToday = true;
        user.Alerts.Add(new ScreenTimeAlertMessage(
            userId,
            $"You have exceeded your screen time limit of {_limit.TotalMinutes:0.##} minutes today. Time for a break!",
            now));
        logger.LogWarning("Screen time limit of {Limit} exceeded", _limit);
    }

    private static TimeSpan Total(UserState user, DateTimeOffset now) =>
        user.Accumulated + (user.RunningSince is { } since ? now - since : TimeSpan.Zero);

    private ScreenTimeStatus ToStatus(string userId, UserState user, DateTimeOffset now)
    {
        var total = Total(user, now);
        return new ScreenTimeStatus(
            userId,
            user.RunningSince is not null,
            Math.Round(total.TotalMinutes, 2),
            _limit.TotalMinutes,
            total > _limit);
    }
}
