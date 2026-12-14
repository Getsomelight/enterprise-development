using Grpc.Net.Client;
using Hotel.Contracts.Grpc;
using Hotel.Generator.Options;
using Hotel.Generator.Services;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddOptions<GeneratorOptions>()
    .BindConfiguration(GeneratorOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

var serverAddress = builder.Configuration["Grpc:ServerAddress"];
if (!Uri.TryCreate(serverAddress, UriKind.Absolute, out var address))
{
    throw new InvalidOperationException(
        "Не задан корректный адрес gRPC-сервера в конфигурации Grpc:ServerAddress.");
}

builder.Services.AddSingleton(GrpcChannel.ForAddress(address));
builder.Services.AddSingleton(serviceProvider =>
    new BookingImport.BookingImportClient(
        serviceProvider.GetRequiredService<GrpcChannel>()));

builder.Services.AddHostedService<BookingGeneratorService>();

await builder.Build().RunAsync();
