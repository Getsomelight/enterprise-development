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

var client = builder.AddProject<Projects.Hotel_Client>("client", launchProfileName: "https")
    .WithEndpoint("https", endpoint =>
    {
        endpoint.IsProxied = false;
        endpoint.TargetPort = endpoint.Port;
    })
    .WithReference(api)
    .WaitFor(api)
    .WithExternalHttpEndpoints()
    .WithUrlForEndpoint("http", url => url.DisplayLocation = UrlDisplayLocation.DetailsOnly);

api.WithEnvironment("Client__Origin", client.GetEndpoint("https"));

builder.Build().Run();
