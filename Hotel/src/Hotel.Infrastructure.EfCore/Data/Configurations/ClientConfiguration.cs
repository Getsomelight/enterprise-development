using Hotel.Domain.Data;
using Hotel.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hotel.Infrastructure.EfCore.Data.Configurations;

/// <summary>
/// Конфигурация таблицы клиентов.
/// </summary>
public class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    /// <summary>
    /// Применяет настройки сопоставления клиента с таблицей базы данных.
    /// </summary>
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.ToTable("Clients");

        builder.HasKey(client => client.Id);

        builder.Property(client => client.PassportNumber)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(client => client.FullName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(client => client.BirthDate)
            .HasColumnType("date");

        builder.Property(client => client.Citizenship)
            .IsRequired()
            .HasMaxLength(80);

        builder.HasIndex(client => client.PassportNumber)
            .IsUnique();

        builder.HasData(new TestData().Clients);
    }
}
