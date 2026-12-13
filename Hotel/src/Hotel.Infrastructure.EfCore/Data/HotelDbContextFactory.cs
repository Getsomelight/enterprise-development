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
        var connectionString =
     Environment.GetEnvironmentVariable("ConnectionStrings__hotel");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Не задана переменная окружения ConnectionStrings__hotel. " +
                "Укажите строку подключения PostgreSQL для запуска EF Core Tools.");
        }

        var options = new DbContextOptionsBuilder<HotelDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new HotelDbContext(options);
    }
}
