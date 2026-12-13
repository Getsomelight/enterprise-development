using Hotel.Domain.Interfaces;
using Hotel.Domain.Models;
using Hotel.Infrastructure.EfCore.Data;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infrastructure.EfCore.Repositories;

/// <summary>
/// Репозиторий клиентов, работающий с PostgreSQL через EF Core.
/// </summary>
public class ClientRepository(HotelDbContext context) : IClientRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Client>> GetAllAsync()
    {
        return await context.Clients
            .AsNoTracking()
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<Client?> GetByIdAsync(int id)
    {
        return await context.Clients.FindAsync(id);
    }

    /// <inheritdoc />
    public async Task<Client> AddAsync(Client client)
    {
        context.Clients.Add(client);
        await context.SaveChangesAsync();
        return client;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(Client client)
    {
        var existing = await context.Clients.FindAsync(client.Id);
        if (existing is null)
            return false;

        existing.PassportNumber = client.PassportNumber;
        existing.FullName = client.FullName;
        existing.BirthDate = client.BirthDate;
        existing.Citizenship = client.Citizenship;

        await context.SaveChangesAsync();
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id)
    {
        var client = await context.Clients.FindAsync(id);
        if (client is null)
            return false;

        context.Clients.Remove(client);
        await context.SaveChangesAsync();
        return true;
    }
}
