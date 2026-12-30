# Screen Time Alert

ASP.NET Core Web API that raises an alert when a user's screen time exceeds one hour in a day.

The API cannot see a screen itself: a client (such as the included web page) calls `start` when use begins and `stop` when it ends.

| Method | URL | Purpose |
| --- | --- | --- |
| POST | `/api/screentime/{userId}/start` | Start a session (409 if already running) |
| POST | `/api/screentime/{userId}/stop` | Stop the session (409 if none is running) |
| GET | `/api/screentime/{userId}` | Today's total and whether the limit is exceeded |
| GET | `/api/screentime/{userId}/alerts` | Alerts raised so far |

## Run

```
dotnet run --project Api
dotnet test Tests
```

Open http://localhost:5080, enter a name, press **Start** and allow notifications.
Keep the tab open: when the limit is passed you get a desktop notification and a pop-up on the page.
 `Api/ScreenTimeAlert.http` has ready-made requests.

To see an alert quickly, use a 10-second limit:

```
dotnet run --project Api -- --ScreenTime:Limit=00:00:10 --ScreenTime:CheckInterval=00:00:01
```

## Notes

- Sessions in the same day are added together; the total resets at midnight, server time.
- Each user gets at most one alert a day. Alerts are logged, returned by the `alerts` endpoint
  and shown by the web page, which checks every 5 seconds (browsers may slow this to about once a
  minute in a background tab).
- Data is kept in memory, so it is lost on restart, and there is no authentication.
