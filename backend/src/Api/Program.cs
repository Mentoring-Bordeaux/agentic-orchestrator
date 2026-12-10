using Api.Auth;
using Api.Workflow;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.AddGitHubAuthentication();
builder.Services.AddWorkflow();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Order matters: real address -> HTTPS -> who are you? -> are you allowed?
app.UseForwardedHeaders();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapDefaultEndpoints();
app.MapAuthEndpoints();
app.MapWorkflowEndpoints();

// Returns a simple message to the frontend.
app.MapGet("/api/hello", () =>
{
    return new[]
    {
        new { message = "Hello from backend" }
    };
})
.WithName("GetHello");

app.Run();
