using Hotel.Domain.Data;
using Hotel.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hotel.Infrastructure.EfCore.Data.Configurations;

/// <summary>
/// Конфигурация бронирований.
/// </summary>
public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    /// <summary>
    /// Применяет настройки сопоставления бронирования с таблицей базы данных.
    /// </summary>
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("Bookings");

        builder.HasKey(booking => booking.Id);

        builder.Property(booking => booking.CheckInDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(booking => booking.Nights)
            .IsRequired();

        builder.HasOne(booking => booking.Client)
            .WithMany()
            .HasForeignKey("ClientId")
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasOne(booking => booking.Room)
            .WithMany()
            .HasForeignKey("RoomId")
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasIndex("ClientId");
        builder.HasIndex("RoomId");

        var bookings = new TestData().Bookings;

        builder.HasData(bookings.Select(booking => new
        {
            booking.Id,
            ClientId = booking.Client.Id,
            RoomId = booking.Room.Id,
            booking.CheckInDate,
            booking.Nights
        }));
    }
}
