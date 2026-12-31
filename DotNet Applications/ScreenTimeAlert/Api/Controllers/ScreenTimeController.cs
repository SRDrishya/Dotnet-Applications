using Microsoft.AspNetCore.Mvc;
using ScreenTimeAlert.Api.Models;
using ScreenTimeAlert.Api.Services;

namespace ScreenTimeAlert.Api.Controllers;

[ApiController]
[Route("api/screentime/{userId:maxlength(100)}")]
public class ScreenTimeController(ScreenTimeService screenTime) : ControllerBase
{
    [HttpPost("start")]
    public ActionResult<ScreenTimeStatus> Start(string userId) =>
        screenTime.Start(userId) is { } status
            ? Ok(status)
            : Problem("A session is already running.", statusCode: StatusCodes.Status409Conflict);

    [HttpPost("stop")]
    public ActionResult<ScreenTimeStatus> Stop(string userId) =>
        screenTime.Stop(userId) is { } status
            ? Ok(status)
            : Problem("No session is running.", statusCode: StatusCodes.Status409Conflict);

    [HttpGet]
    public ActionResult<ScreenTimeStatus> GetStatus(string userId) => Ok(screenTime.GetStatus(userId));

    [HttpGet("alerts")]
    public ActionResult<IReadOnlyList<ScreenTimeAlertMessage>> GetAlerts(string userId) =>
        Ok(screenTime.GetAlerts(userId));
}
