var builder = DistributedApplication.CreateBuilder(args);

var ledger = builder.AddDotnetProject("ledger", "../Cohesive.Ledger/Cohesive.Ledger.csproj")
    .WithHttpHealthCheck("/health")
    .WithExternalHttpEndpoints();

var webfrontend = builder.AddViteApp("webfrontend", "../frontend")
    .WithReference(ledger)
    .WaitFor(ledger);

ledger.PublishWithContainerFiles(webfrontend, "wwwroot");

builder.Build().Run();