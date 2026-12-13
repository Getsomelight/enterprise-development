using Hotel.Domain.Interfaces;
using Hotel.Domain.Models;
using Hotel.Infrastructure.EfCore.Data;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infrastructure.EfCore.Repositories;

/// <summary>
/// Репозиторий типов номеров, работающий с PostgreSQL через EF Core.
/// </summary>
public class RoomTypeRepository(HotelDbContext context) : IRoomTypeRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<RoomType>> GetAllAsync()
    {
        return await context.RoomTypes
            .AsNoTracking()
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<RoomType?> GetByIdAsync(int id)
    {
        return await context.RoomTypes.FindAsync(id);
    }

    /// <inheritdoc />
    public async Task<RoomType> AddAsync(RoomType roomType)
    {
        context.RoomTypes.Add(roomType);
        await context.SaveChangesAsync();
        return roomType;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(RoomType roomType)
    {
        var existing = await context.RoomTypes.FindAsync(roomType.Id);
        if (existing is null)
            return false;

        existing.Category = roomType.Category;
        existing.Area = roomType.Area;
        existing.BedCount = roomType.BedCount;
        existing.HasBathroom = roomType.HasBathroom;
        existing.PricePerNight = roomType.PricePerNight;

        await context.SaveChangesAsync();
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id)
    {
        var roomType = await context.RoomTypes.FindAsync(id);
        if (roomType is null)
            return false;

        context.RoomTypes.Remove(roomType);
        await context.SaveChangesAsync();
        return true;
    }
}
