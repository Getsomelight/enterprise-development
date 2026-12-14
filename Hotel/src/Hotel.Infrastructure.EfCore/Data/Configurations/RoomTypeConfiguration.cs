using Hotel.Domain.Data;
using Hotel.Domain.Shared.Enums;
using Hotel.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hotel.Infrastructure.EfCore.Data.Configurations;

/// <summary>
/// Конфигурация справочника типов номеров.
/// </summary>
public class RoomTypeConfiguration : IEntityTypeConfiguration<RoomType>
{
    /// <summary>
    /// Применяет настройки сопоставления типа номера с таблицей базы данных.
    /// </summary>
    public void Configure(EntityTypeBuilder<RoomType> builder)
    {
        builder.ToTable("RoomTypes");

        builder.HasKey(type => type.Id);

        builder.Property(type => type.Category)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(type => type.Area)
            .IsRequired();

        builder.Property(type => type.BedCount)
            .IsRequired();

        builder.Property(type => type.HasBathroom)
            .IsRequired();

        builder.Property(type => type.PricePerNight)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasData(new TestData().RoomTypes);
    }
}
