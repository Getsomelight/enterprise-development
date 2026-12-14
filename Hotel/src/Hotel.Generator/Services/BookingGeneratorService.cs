using Grpc.Core;
using Hotel.Contracts.Grpc;
using Hotel.Generator.Generation;
using Hotel.Generator.Options;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Hotel.Generator.Services;

/// <summary>
/// Фоновая служба генерирует бронирования, проверяет доступность API и отправляет контракты
/// одним клиентским gRPC-потоком.
/// </summary>
/// <param name="client">gRPC-клиент сервера гостиницы.</param>
/// <param name="options">Настройки генерации и повторного подключения.</param>
/// <param name="lifetime">Управление завершением процесса генератора.</param>
/// <param name="logger">Журнал работы генератора.</param>
public sealed class BookingGeneratorService(
    BookingImport.BookingImportClient client,
    IOptions<GeneratorOptions> options,
    IHostApplicationLifetime lifetime,
    ILogger<BookingGeneratorService> logger) : BackgroundService
{
    private readonly GeneratorOptions _settings = options.Value;

    /// <summary>Запускает проверку API и передаёт сгенерированные бронирования потоком.</summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await WaitForApiAsync(stoppingToken);
            await SendBookingsAsync(stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("Генерация бронирований отменена.");
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Генератор не смог завершить передачу бронирований.");
            throw;
        }
        finally
        {
            lifetime.StopApplication();
        }
    }

    /// <summary>Повторяет проверку gRPC endpoint, пока API не станет доступно.</summary>
    private async Task WaitForApiAsync(CancellationToken cancellationToken)
    {
        var delay = TimeSpan.FromSeconds(_settings.InitialRetryDelaySeconds);

        for (var attempt = 1; attempt <= _settings.MaxConnectionAttempts; attempt++)
        {
            try
            {
                using var call = client.CheckReadyAsync(
                    new ReadyRequest(),
                    deadline: DateTime.UtcNow.AddSeconds(5),
                    cancellationToken: cancellationToken);

                var response = await call.ResponseAsync;
                if (response.Ready)
                {
                    logger.LogInformation("gRPC-сервер гостиницы готов к приёму бронирований.");
                    return;
                }

                logger.LogWarning(
                    "gRPC-сервер пока не готов. Попытка {Attempt} из {MaxAttempts}.",
                    attempt,
                    _settings.MaxConnectionAttempts);
            }
            catch (RpcException exception) when (
                exception.StatusCode is StatusCode.Unavailable or StatusCode.DeadlineExceeded)
            {
                logger.LogWarning(
                    "gRPC-сервер недоступен: {Reason}. Попытка {Attempt} из {MaxAttempts}, повтор через {Delay} с.",
                    exception.Status.Detail,
                    attempt,
                    _settings.MaxConnectionAttempts,
                    delay.TotalSeconds);
            }

            if (attempt < _settings.MaxConnectionAttempts)
            {
                await Task.Delay(delay, cancellationToken);
                delay = TimeSpan.FromSeconds(Math.Min(delay.TotalSeconds * 2, 30));
            }
        }

        throw new InvalidOperationException(
            $"gRPC-сервер не стал доступен за {_settings.MaxConnectionAttempts} попыток.");
    }

    /// <summary>Передаёт все сгенерированные бронирования в одном клиентском потоке.</summary>
    private async Task SendBookingsAsync(CancellationToken cancellationToken)
    {
        var startOffsetDays = Random.Shared.Next(30, 30000);
        using var call = client.ImportBookings(cancellationToken: cancellationToken);

        logger.LogInformation(
            "Генератор запущен: всего {Total} бронирований, размер группы {Batch}, пауза {Delay} с.",
            _settings.TotalBookings,
            _settings.BatchSize,
            _settings.DelayBetweenBatchesSeconds);

        for (var index = 0; index < _settings.TotalBookings; index++)
        {
            var contract = BookingGenerator.Generate(index, startOffsetDays);
            await call.RequestStream.WriteAsync(contract);

            var sent = index + 1;
            logger.LogDebug(
                "Бронирование {Number} отправлено в gRPC-поток: клиент {ClientId}, номер {RoomId}.",
                sent,
                contract.ClientId,
                contract.RoomId);

            if (sent % _settings.BatchSize == 0 && sent < _settings.TotalBookings
                && _settings.DelayBetweenBatchesSeconds > 0)
            {
                await Task.Delay(
                    TimeSpan.FromSeconds(_settings.DelayBetweenBatchesSeconds),
                    cancellationToken);
            }
        }

        await call.RequestStream.CompleteAsync();
        var summary = await call.ResponseAsync;

        logger.LogInformation(
            "Передача завершена: отправлено {Sent}, сервер получил {Received}, сохранено {Saved}, отклонено {Rejected}.",
            _settings.TotalBookings,
            summary.ReceivedCount,
            summary.SavedCount,
            summary.RejectedCount);

        foreach (var error in summary.Errors)
            logger.LogWarning("Сервер отклонил контракт: {Error}", error);
    }
}
