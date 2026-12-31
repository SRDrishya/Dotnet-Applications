namespace ScreenTimeAlert.Api.Models;

public record ScreenTimeStatus(
    string UserId,
    bool IsActive,
    double MinutesToday,
    double LimitMinutes,
    bool LimitExceeded);

public record ScreenTimeAlertMessage(
    string UserId,
    string Message,
    DateTimeOffset TriggeredAt);
