using Hotel.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infrastructure.EfCore.Data;

/// <summary>
/// Контекст базы данных гостиницы.
/// </summary>
/// <param name="options">Параметры подключения к PostgreSQL.</param>
public class HotelDbContext(DbContextOptions<HotelDbContext> options) : DbContext(options)
{
    /// <summary>Таблица клиентов.</summary>
    public DbSet<Client> Clients => Set<Client>();

    /// <summary>Таблица типов номеров.</summary>
    public DbSet<RoomType> RoomTypes => Set<RoomType>();

    /// <summary>Таблица номеров.</summary>
    public DbSet<Room> Rooms => Set<Room>();

    /// <summary>Таблица бронирований.</summary>
    public DbSet<Booking> Bookings => Set<Booking>();

    /// <summary>
    /// Применяет конфигурации сущностей из текущей сборки.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HotelDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
