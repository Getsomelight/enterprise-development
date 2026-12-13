using Hotel.Domain.Data;
using Hotel.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hotel.Infrastructure.EfCore.Data.Configurations;

/// <summary>
/// Конфигурация гостиничных номеров.
/// </summary>
public class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    /// <summary>
    /// Применяет настройки сопоставления номера с таблицей базы данных.
    /// </summary>
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        builder.ToTable("Rooms");

        builder.HasKey(room => room.Id);

        builder.Property(room => room.RoomNumber)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(room => room.Floor)
            .IsRequired();

        builder.Property(room => room.HasBalcony)
            .IsRequired();

        builder.HasOne(room => room.Type)
            .WithMany()
            .HasForeignKey("TypeId")
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasIndex("TypeId");

        builder.HasIndex(room => room.RoomNumber)
            .IsUnique();

        var rooms = new TestData().Rooms;

        builder.HasData(rooms.Select(room => new
        {
            room.Id,
            room.RoomNumber,
            room.Floor,
            room.HasBalcony,
            TypeId = room.Type.Id
        }));
    }
}
