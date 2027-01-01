using ScreenTimeAlert.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOptions<ScreenTimeOptions>()
    .BindConfiguration(ScreenTimeOptions.SectionName)
    .Validate(o => o.Limit > TimeSpan.Zero && o.CheckInterval > TimeSpan.Zero,
        "ScreenTime:Limit and ScreenTime:CheckInterval must be greater than zero.")
    .ValidateOnStart();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<ScreenTimeService>();
builder.Services.AddHostedService<ScreenTimeMonitor>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

app.Run();
