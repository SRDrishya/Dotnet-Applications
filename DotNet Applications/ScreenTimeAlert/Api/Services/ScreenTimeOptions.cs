namespace ScreenTimeAlert.Api.Services;

public class ScreenTimeOptions
{
    public const string SectionName = "ScreenTime";

    /// <summary>Daily screen time allowed before an alert is raised.</summary>
    public TimeSpan Limit { get; set; } = TimeSpan.FromHours(1);

    /// <summary>How often the background service looks for exceeded limits.</summary>
    public TimeSpan CheckInterval { get; set; } = TimeSpan.FromSeconds(10);
}
