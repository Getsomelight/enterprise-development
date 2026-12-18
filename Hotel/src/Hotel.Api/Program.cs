using Hotel.Api.Middleware;
using Hotel.Api.Grpc;
using Hotel.Application.Services;
using Hotel.Contracts.Interfaces;
using Hotel.Domain.Interfaces;
using Hotel.Infrastructure.EfCore;
using Hotel.Infrastructure.EfCore.Data;
using Hotel.Infrastructure.EfCore.Repositories;
using Hotel.ServiceDefaults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Логируем поля, которые не прошли автоматическую проверку входной модели.
builder.AddServiceDefaults();

// Aspire передаёт строку подключения из ресурса PostgreSQL с именем "hotel".
builder.AddNpgsqlDbContext<HotelDbContext>("hotel");

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
    .ConfigureApiBehaviorOptions(options =>
    {
        var defaultResponseFactory = options.InvalidModelStateResponseFactory;

        options.InvalidModelStateResponseFactory = context =>
        {
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
            var invalidFields = context.ModelState
                .Where(entry => entry.Value?.Errors.Count > 0)
                .Select(entry => entry.Key);

            logger.LogWarning("Некорректные данные запроса {Method} {Path}. Поля: {Fields}",
                context.HttpContext.Request.Method,
                context.HttpContext.Request.Path,
                string.Join(", ", invalidFields));

            return defaultResponseFactory(context);
        };
    });

builder.Services.AddOpenApi();
builder.Services.AddGrpc();

// Браузерный клиент
var clientOrigin = builder.Configuration["Client:Origin"];
if (!string.IsNullOrWhiteSpace(clientOrigin))
{
    builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
        policy.WithOrigins(clientOrigin).AllowAnyHeader().AllowAnyMethod()));
}

// Репозитории работают с PostgreSQL через единый scoped DbContext.
builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<IRoomRepository, RoomRepository>();
builder.Services.AddScoped<IRoomTypeRepository, RoomTypeRepository>();

// Сервисы содержат бизнес-правила и преобразуют доменные модели в DTO.
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IRoomService, RoomService>();
builder.Services.AddScoped<IRoomTypeService, RoomTypeService>();
builder.Services.AddScoped<IBookingService, BookingService>();

// Синхронизирует связанные операции внутри одного экземпляра API.
builder.Services.AddSingleton<IRelationshipLock, RelationshipLock>();
var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

// Применяем миграции и создаём таблицы при запуске в Development.
if (app.Environment.IsDevelopment())
{
    await using var scope = app.Services.CreateAsyncScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<HotelDbContext>();
    await dbContext.Database.MigrateAsync();
}

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Hotel API v1");
    });
}

app.UseHttpsRedirection();

// CORS нужен REST-запросам из Blazor WebAssembly.
// gRPC-импорт генератора остаётся server-to-server.
if (!string.IsNullOrWhiteSpace(clientOrigin))
    app.UseCors();

app.MapControllers();
app.MapGrpcService<BookingImportGrpcService>();

app.Run();

/// <summary>Точка входа API, доступная для интеграционных тестов.</summary>
public partial class Program
{
}
