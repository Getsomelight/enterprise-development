using Hotel.Domain.Interfaces;
using Hotel.Domain.Models;
using Hotel.Infrastructure.EfCore.Data;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infrastructure.EfCore.Repositories;

/// <summary>
/// Репозиторий бронирований.
/// Для бронирований загружаются клиент, номер и тип номера.
/// </summary>
public class BookingRepository(HotelDbContext context) : IBookingRepository
{
    private IQueryable<Booking> WithRelatedEntities()
    {
        return context.Bookings
            .Include(booking => booking.Client)
            .Include(booking => booking.Room)
                .ThenInclude(room => room.Type);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Booking>> GetAllAsync()
    {
        return await WithRelatedEntities()
            .AsNoTracking()
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<Booking?> GetByIdAsync(int id)
    {
        return await WithRelatedEntities()
            .FirstOrDefaultAsync(booking => booking.Id == id);
    }

    /// <inheritdoc />
    public async Task<Booking> AddAsync(Booking booking)
    {
        context.Bookings.Add(booking);
        await context.SaveChangesAsync();
        return booking;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(Booking booking)
    {
        var existing = await context.Bookings.FindAsync(booking.Id);
        if (existing is null)
            return false;

        existing.Client = booking.Client;
        existing.Room = booking.Room;
        existing.CheckInDate = booking.CheckInDate;
        existing.Nights = booking.Nights;

        await context.SaveChangesAsync();
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id)
    {
        var booking = await context.Bookings.FindAsync(id);
        if (booking is null)
            return false;

        context.Bookings.Remove(booking);
        await context.SaveChangesAsync();
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> HasBookingsForClientAsync(int clientId)
    {
        return await context.Bookings
            .AnyAsync(booking => EF.Property<int>(booking, "ClientId") == clientId);
    }

    /// <inheritdoc />
    public async Task<bool> HasBookingsForRoomAsync(int roomId)
    {
        return await context.Bookings
            .AnyAsync(booking => EF.Property<int>(booking, "RoomId") == roomId);
    }
}
