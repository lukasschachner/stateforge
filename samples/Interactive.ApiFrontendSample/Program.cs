using Interactive.ApiFrontendSample.Features.OrderWorkflow;
using StateForge.DependencyInjection.Validation;

if (args.Contains("--smoke-test", StringComparer.OrdinalIgnoreCase))
{
    await OrderWorkflowSmokeRunner.RunAsync().ConfigureAwait(false);
    return;
}

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOrderWorkflowDemo();

var app = builder.Build();
var validation = await app.Services.GetRequiredService<IStateMachineRegistrationValidator>().ValidateAsync().ConfigureAwait(false);
if (!validation.Succeeded)
    throw new InvalidOperationException(validation.ToDisplayString());
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapOrderWorkflowApi();
app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }));
app.MapFallbackToFile("index.html");

await app.RunAsync().ConfigureAwait(false);
