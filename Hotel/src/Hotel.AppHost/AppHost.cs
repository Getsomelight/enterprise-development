var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithDataVolume();

var database = postgres.AddDatabase("hotel");

builder.AddProject<Projects.Hotel_Api>("api")
    .WithReference(database)
    .WaitFor(database);

builder.Build().Run();
