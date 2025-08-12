using System.Diagnostics;

var builder = DistributedApplication.CreateBuilder(args);

var youthOutcomesConnString = builder.AddConnectionString("YouthOutcomesModel");

var myDataBack = builder.AddProject<Projects.MyDataBack>("mydataback")
    .WithReference(youthOutcomesConnString);

myDataBack.WithCommand("swagger-ui-docs", "Swagger UI Docs", executeCommand: async _ =>
    {
        try
        {
            Process.Start(new ProcessStartInfo($"{myDataBack.GetEndpoint("https").Url}/swagger") { UseShellExecute = true });
            return new ExecuteCommandResult { Success = true };
        }
        catch (Exception ex)
        {
            return new ExecuteCommandResult { Success = false, ErrorMessage = ex.Message };
        }
    }, new CommandOptions
    {
        UpdateState = context => context.ResourceSnapshot.HealthStatus == Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Healthy ?
                ResourceCommandState.Enabled : ResourceCommandState.Disabled,
        IconName = "Document",
        IconVariant = IconVariant.Filled
    }
);

builder.AddNpmApp("mydatafront", "../MyDataFront")
    .WithReference(myDataBack)
    .WithHttpEndpoint(env: "PORT")
    .WithExternalHttpEndpoints();

builder.Build().Run();