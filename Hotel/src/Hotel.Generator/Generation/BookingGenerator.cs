using Bogus;
using Google.Protobuf.WellKnownTypes;
using Hotel.Contracts.Grpc;

namespace Hotel.Generator.Generation;

/// <summary>Создаёт контракты бронирований с помощью Bogus.</summary>
public static class BookingGenerator
{
    private const int InitialClientCount = 10;
    private const int InitialRoomCount = 10;
    private const int MinNights = 1;
    private const int MaxNights = 5;
    private const int DaysBetweenBookingsForSameRoom = 70;

    /// <summary>
    /// Создаёт заданное количество бронирований. Идентификаторы ссылаются на начальные записи,
    /// а даты одного и того же номера не пересекаются в рамках одной генерации.
    /// </summary>
    /// <param name="count">Количество контрактов для генерации.</param>
    /// <returns>Список контрактов бронирований в формате protobuf.</returns>
    public static IList<BookingContract> Generate(int count)
    {
        if (count < 0)
            throw new ArgumentOutOfRangeException(nameof(count));

        var randomizer = new Faker();
        var baseDate = DateTime.UtcNow.Date.AddDays(randomizer.Random.Int(30, 30_000));

        var bookingFaker = new Faker<BookingContract>()
            .RuleFor(booking => booking.ClientId,
                faker => faker.Random.Int(1, InitialClientCount))
            .RuleFor(booking => booking.RoomId,
                faker => faker.IndexFaker % InitialRoomCount + 1)
            .RuleFor(booking => booking.CheckInDate, faker =>
            {
                var bookingIndex = faker.IndexFaker;
                var roomIndex = bookingIndex % InitialRoomCount;
                var bookingCycle = bookingIndex / InitialRoomCount;
                var checkInDate = baseDate.AddDays(
                    bookingCycle * DaysBetweenBookingsForSameRoom + roomIndex * 7);

                return Timestamp.FromDateTime(checkInDate);
            })
            .RuleFor(booking => booking.Nights,
                faker => faker.Random.Int(MinNights, MaxNights));

        return bookingFaker.Generate(count);
    }
}
