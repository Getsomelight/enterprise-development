using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Hotel.Infrastructure.EfCore.Data;

/// <summary>
/// Создаёт контекст для команд EF Core Tools без запуска Aspire и API.
/// </summary>
public class HotelDbContextFactory : IDesignTimeDbContextFactory<HotelDbContext>
{
    /// <summary>
    /// Создаёт контекст с локальной строкой подключения.
    /// При создании миграции само подключение к базе не требуется.
    /// </summary>
    public HotelDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<HotelDbContext>()
            .UseNpgsql(
                "Host=localhost;Port=5432;Database=hotel;Username=postgres;Password=postgres")
            .Options;

        return new HotelDbContext(options);
    }
}
