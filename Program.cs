var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Ok(new { service = "vote-app", status = "healthy" }));
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapPost("/cast", (VoteRequest vote) =>
{
    // In production: persist to PostgreSQL via ConnectionStrings__Default
    return Results.Ok(new { message = $"Vote recorded for {vote.Choice}" });
});

app.Run("http://0.0.0.0:8080");

record VoteRequest(string Choice);
