var builder = DistributedApplication.CreateBuilder(args);
var api = builder.AddProject<Projects.Api>("api");


builder.AddJavaScriptApp("frontend", "../../../frontend", "dev")
       // Fixed port: the GitHub App callback URL points to http://localhost:3000
       .WithHttpEndpoint(port: 3000, env: "PORT")
       .WithEnvironment("NUXT_BACKEND_API_BASE", api.GetEndpoint("http"))
       .WithReference(api)
       .WaitFor(api);

builder.Build().Run();