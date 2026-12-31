using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using ScreenTimeAlert.Api.Models;

namespace ScreenTimeAlert.Tests;

public class ScreenTimeApiTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Start_status_and_stop_work_over_http()
    {
        var start = await _client.PostAsync("/api/screentime/alice/start", null);
        Assert.Equal(HttpStatusCode.OK, start.StatusCode);

        var status = await _client.GetFromJsonAsync<ScreenTimeStatus>("/api/screentime/alice");
        Assert.True(status!.IsActive);
        Assert.Equal(60, status.LimitMinutes);

        var secondStart = await _client.PostAsync("/api/screentime/alice/start", null);
        Assert.Equal(HttpStatusCode.Conflict, secondStart.StatusCode);

        var stop = await _client.PostAsync("/api/screentime/alice/stop", null);
        Assert.False((await stop.Content.ReadFromJsonAsync<ScreenTimeStatus>())!.IsActive);
    }

    [Fact]
    public async Task Stop_without_a_session_is_a_conflict()
    {
        var stop = await _client.PostAsync("/api/screentime/nobody/stop", null);
        Assert.Equal(HttpStatusCode.Conflict, stop.StatusCode);
    }

    [Fact]
    public async Task Home_page_is_served()
    {
        var page = await _client.GetStringAsync("/");
        Assert.Contains("Screen time today", page);
    }
}
