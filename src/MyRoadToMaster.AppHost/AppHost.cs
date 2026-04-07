var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("pgsql")
    .AddDatabase("myroadtomaster");

builder.AddProject<Projects.MyRoadToMaster_Web>("web")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health", endpointName: "http")
    .WithReference(postgres)
    .WaitFor(postgres);

builder.Build().Run();
