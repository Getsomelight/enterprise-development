var builder = DistributedApplication.CreateBuilder(args);

var postgresPassword = builder.AddParameter(
    "postgres-password",
    secret: true);

var postgres = builder.AddPostgres(
        "postgres",
        password: postgresPassword)
    .WithLifetime(ContainerLifetime.Persistent)
    .WithDataVolume();

var database = postgres.AddDatabase("hotel");

builder.AddProject<Projects.Hotel_Api>("api")
    .WithReference(database)
    .WaitFor(database);

builder.Build().Run();