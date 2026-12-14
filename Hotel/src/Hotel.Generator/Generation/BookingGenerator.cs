using Google.Protobuf.WellKnownTypes;
using Hotel.Contracts.Grpc;

namespace Hotel.Generator.Generation;

/// <summary>Создаёт корректные контракты бронирований для отправки на сервер гостиницы.</summary>
public static class BookingGenerator
{
    /// <summary>
    /// Создаёт одно бронирование со ссылками на существующие начальные записи.
    /// Для одного номера даты в пределах одной генерации не пересекаются.
    /// </summary>
    /// <param name="index">Порядковый номер контракта в текущем потоке.</param>
    /// <param name="startOffsetDays">Случайное смещение базовой даты для нового запуска генератора.</param>
    /// <returns>Контракт бронирования в формате protobuf.</returns>
    public static BookingContract Generate(int index, int startOffsetDays)
    {
        var checkInDate = DateTime.UtcNow.Date.AddDays(startOffsetDays + index * 7);

        return new BookingContract
        {
            ClientId = Random.Shared.Next(1, 11),
            RoomId = index % 10 + 1,
            CheckInDate = Timestamp.FromDateTime(checkInDate),
            Nights = Random.Shared.Next(1, 6)
        };
    }
}
