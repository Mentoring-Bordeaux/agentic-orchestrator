using Api.Auth;
using Api.GitHub;
using Api.Workflow;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.AddGitHubAuthentication();
builder.Services.AddGitHubRepositoryServices();
builder.Services.AddGitHubTicketServices();
builder.Services.AddWorkflow();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Order matters: real address -> HTTPS -> who are you? -> are you allowed?
app.UseForwardedHeaders();
// Locally the backend is only called through the Nuxt proxy over plain http.
// Redirecting to https would send the browser straight to the backend and bypass the proxy.
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapDefaultEndpoints();
app.MapAuthEndpoints();
app.MapGitHubRepositoryEndpoints();
app.MapGitHubTicketEndpoints();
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
