var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new
{
    message = "Hello from Azure App Service!",
    application = "Azure App Service Hands-on Demo",
    environment = app.Environment.EnvironmentName,
    utcTime = DateTime.UtcNow
}));

app.MapGet("/api/hello", (string? name) =>
{
    var displayName = string.IsNullOrWhiteSpace(name) ? "Azure Learner" : name;

    return Results.Ok(new
    {
        message = $"Hello, {displayName}!",
        hostedOn = "Azure App Service"
    });
});

app.Run();
