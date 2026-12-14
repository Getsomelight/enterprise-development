using System.ComponentModel.DataAnnotations;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Hotel.Contracts.Dto;
using Hotel.Contracts.Exceptions;
using Hotel.Contracts.Grpc;
using Hotel.Contracts.Interfaces;

namespace Hotel.Api.Grpc;

/// <summary>
/// Принимает поток сгенерированных бронирований и сохраняет их через общий сервис приложения.
/// </summary>
/// <param name="bookingService">Сервис бронирований, содержащий проверки и запись в PostgreSQL.</param>
/// <param name="logger">Журнал событий обработки потока.</param>
public sealed class BookingImportGrpcService(
    IBookingService bookingService,
    ILogger<BookingImportGrpcService> logger) : BookingImport.BookingImportBase
{
    /// <summary>
    /// Сообщает генератору, что gRPC endpoint API доступен.
    /// </summary>
    public override Task<ReadyResponse> CheckReady(ReadyRequest request, ServerCallContext context)
    {
        return Task.FromResult(new ReadyResponse { Ready = true });
    }

    /// <summary>
    /// Читает входящий поток бронирований и по одному передаёт их в сервис приложения.
    /// </summary>
    public override async Task<BookingImportSummary> ImportBookings(
        IAsyncStreamReader<BookingContract> requestStream,
        ServerCallContext context)
    {
        var summary = new BookingImportSummary();

        await foreach (var contract in requestStream.ReadAllAsync(context.CancellationToken))
        {
            summary.ReceivedCount++;

            try
            {
                var checkInDate = ConvertCheckInDate(contract.CheckInDate);
                var request = new BookingEditDto
                {
                    ClientId = contract.ClientId,
                    RoomId = contract.RoomId,
                    CheckInDate = checkInDate,
                    Nights = contract.Nights
                };

                await bookingService.AddAsync(request);
                summary.SavedCount++;
            }
            catch (Exception exception) when (
                exception is ValidationException or ResourceConflictException)
            {
                summary.RejectedCount++;
                if (summary.Errors.Count < 20)
                    summary.Errors.Add($"Бронирование {summary.ReceivedCount}: {exception.Message}");

                logger.LogWarning(
                    "Сгенерированное бронирование {Number} отклонено: {Reason}",
                    summary.ReceivedCount,
                    exception.Message);
            }
        }

        logger.LogInformation(
            "Поток бронирований обработан: получено {Received}, сохранено {Saved}, отклонено {Rejected}",
            summary.ReceivedCount,
            summary.SavedCount,
            summary.RejectedCount);

        return summary;
    }

    /// <summary>
    /// Преобразует protobuf Timestamp в дату заезда и проверяет корректность значения.
    /// </summary>
    private static DateTime ConvertCheckInDate(Timestamp timestamp)
    {
        if (timestamp.Seconds == 0 && timestamp.Nanos == 0)
            throw new ValidationException("Не указана дата заезда.");

        try
        {
            return timestamp.ToDateTime().Date;
        }
        catch (Exception exception) when (
            exception is InvalidOperationException or ArgumentOutOfRangeException)
        {
            throw new ValidationException("Передана некорректная дата заезда.");
        }
    }
}
