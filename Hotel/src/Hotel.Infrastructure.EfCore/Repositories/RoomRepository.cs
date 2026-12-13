using Hotel.Domain.Interfaces;
using Hotel.Domain.Models;
using Hotel.Infrastructure.EfCore.Data;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infrastructure.EfCore.Repositories;

/// <summary>
/// Репозиторий гостиничных номеров.
/// Номера загружаются вместе с типами для формирования DTO и аналитики.
/// </summary>
public class RoomRepository(HotelDbContext context) : IRoomRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Room>> GetAllAsync()
    {
        return await context.Rooms
            .AsNoTracking()
            .Include(room => room.Type)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<Room?> GetByIdAsync(int id)
    {
        return await context.Rooms
            .Include(room => room.Type)
            .FirstOrDefaultAsync(room => room.Id == id);
    }

    /// <inheritdoc />
    public async Task<Room> AddAsync(Room room)
    {
        context.Rooms.Add(room);
        await context.SaveChangesAsync();
        return room;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(Room room)
    {
        var existing = await context.Rooms.FindAsync(room.Id);
        if (existing is null)
            return false;

        existing.RoomNumber = room.RoomNumber;
        existing.Floor = room.Floor;
        existing.HasBalcony = room.HasBalcony;
        existing.Type = room.Type;

        await context.SaveChangesAsync();
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id)
    {
        var room = await context.Rooms.FindAsync(id);
        if (room is null)
            return false;

        context.Rooms.Remove(room);
        await context.SaveChangesAsync();
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> HasRoomsForTypeAsync(int roomTypeId)
    {
        return await context.Rooms
            .AnyAsync(room => EF.Property<int>(room, "TypeId") == roomTypeId);
    }
}
