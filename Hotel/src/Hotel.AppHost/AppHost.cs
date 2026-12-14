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

var api = builder.AddProject<Projects.Hotel_Api>("api", launchProfileName: "https")
    .WithReference(database)
    .WaitFor(database);

api.WithEndpoint("https", endpoint => endpoint.IsProxied = false);

builder.AddProject<Projects.Hotel_Generator>("generator")
    .WithEnvironment("Grpc__ServerAddress", api.GetEndpoint("https"))
    .WaitFor(api);

builder.Build().Run();
