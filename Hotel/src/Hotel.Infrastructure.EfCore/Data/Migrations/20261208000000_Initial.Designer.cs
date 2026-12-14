using System;
using Hotel.Domain.Shared.Enums;
using Hotel.Infrastructure.EfCore.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Hotel.Infrastructure.EfCore.Data.Migrations;

/// <summary>
/// Снимок модели для последующего сравнения при создании миграций.
/// </summary>
[DbContext(typeof(HotelDbContext))]
[Migration("20261208000000_Initial")]
public partial class Initial
{
    /// <inheritdoc />
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "10.0.12")
            .HasAnnotation("Relational:MaxIdentifierLength", 63)
            .HasAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

        modelBuilder.Entity("Hotel.Domain.Models.Client", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("integer")
                .HasAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            b.Property<DateTime>("BirthDate").HasColumnType("date");
            b.Property<string>("Citizenship").IsRequired().HasMaxLength(80).HasColumnType("character varying(80)");
            b.Property<string>("FullName").IsRequired().HasMaxLength(150).HasColumnType("character varying(150)");
            b.Property<string>("PassportNumber").IsRequired().HasMaxLength(20).HasColumnType("character varying(20)");

            b.HasKey("Id");
            b.HasIndex("PassportNumber").IsUnique();
            b.ToTable("Clients");

            b.HasData(
                new { Id = 1, PassportNumber = "4510 123456", FullName = "Алексеев Алексей Алексеевич", BirthDate = new DateTime(1980, 5, 12), Citizenship = "РФ" },
                new { Id = 2, PassportNumber = "4511 234567", FullName = "Борисов Борис Борисович", BirthDate = new DateTime(1992, 8, 23), Citizenship = "РФ" },
                new { Id = 3, PassportNumber = "4512 345678", FullName = "Волкова Виктория Владимировна", BirthDate = new DateTime(1988, 11, 3), Citizenship = "РФ" },
                new { Id = 4, PassportNumber = "4513 456789", FullName = "Григорьев Григорий Григорьевич", BirthDate = new DateTime(1975, 2, 14), Citizenship = "РФ" },
                new { Id = 5, PassportNumber = "4514 567890", FullName = "Дмитриева Дарья Дмитриевна", BirthDate = new DateTime(1995, 7, 30), Citizenship = "РФ" },
                new { Id = 6, PassportNumber = "4515 678901", FullName = "Егоров Егор Егорович", BirthDate = new DateTime(1983, 9, 15), Citizenship = "РФ" },
                new { Id = 7, PassportNumber = "4516 789012", FullName = "Жукова Жанна Жановна", BirthDate = new DateTime(1990, 12, 5), Citizenship = "РФ" },
                new { Id = 8, PassportNumber = "4517 890123", FullName = "Зайцев Захар Захарович", BirthDate = new DateTime(1979, 4, 18), Citizenship = "РФ" },
                new { Id = 9, PassportNumber = "4518 901234", FullName = "Иванова Ирина Игоревна", BirthDate = new DateTime(1998, 1, 22), Citizenship = "РФ" },
                new { Id = 10, PassportNumber = "4519 012345", FullName = "Козлов Константин Кириллович", BirthDate = new DateTime(1986, 6, 9), Citizenship = "РФ" });
        });

        modelBuilder.Entity("Hotel.Domain.Models.RoomType", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("integer")
                .HasAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            b.Property<RoomCategory>("Category").HasConversion<int>().HasColumnType("integer");
            b.Property<double>("Area").HasColumnType("double precision");
            b.Property<int>("BedCount").HasColumnType("integer");
            b.Property<bool>("HasBathroom").HasColumnType("boolean");
            b.Property<decimal>("PricePerNight").HasPrecision(18, 2).HasColumnType("numeric(18,2)");

            b.HasKey("Id");
            b.ToTable("RoomTypes");

            b.HasData(
                new { Id = 1, Category = RoomCategory.Economy, Area = 14.0, BedCount = 1, HasBathroom = true, PricePerNight = 1200m },
                new { Id = 2, Category = RoomCategory.Standard, Area = 20.0, BedCount = 2, HasBathroom = true, PricePerNight = 2200m },
                new { Id = 3, Category = RoomCategory.Luxury, Area = 35.0, BedCount = 2, HasBathroom = true, PricePerNight = 4500m },
                new { Id = 4, Category = RoomCategory.Apartment, Area = 55.0, BedCount = 3, HasBathroom = true, PricePerNight = 7500m },
                new { Id = 5, Category = RoomCategory.Economy, Area = 10.0, BedCount = 1, HasBathroom = true, PricePerNight = 800m },
                new { Id = 6, Category = RoomCategory.Standard, Area = 24.0, BedCount = 2, HasBathroom = true, PricePerNight = 2800m },
                new { Id = 7, Category = RoomCategory.Luxury, Area = 45.0, BedCount = 3, HasBathroom = true, PricePerNight = 6000m },
                new { Id = 8, Category = RoomCategory.Standard, Area = 18.0, BedCount = 1, HasBathroom = true, PricePerNight = 1900m },
                new { Id = 9, Category = RoomCategory.Economy, Area = 16.0, BedCount = 2, HasBathroom = true, PricePerNight = 1600m },
                new { Id = 10, Category = RoomCategory.Luxury, Area = 50.0, BedCount = 4, HasBathroom = true, PricePerNight = 8000m });
        });

        modelBuilder.Entity("Hotel.Domain.Models.Room", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("integer")
                .HasAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            b.Property<int>("Floor").HasColumnType("integer");
            b.Property<bool>("HasBalcony").HasColumnType("boolean");
            b.Property<string>("RoomNumber").IsRequired().HasMaxLength(10).HasColumnType("character varying(10)");
            b.Property<int>("TypeId").HasColumnType("integer");

            b.HasKey("Id");
            b.HasIndex("RoomNumber").IsUnique();
            b.HasIndex("TypeId");
            b.ToTable("Rooms");

            b.HasData(
                new { Id = 1, RoomNumber = "101", Floor = 1, HasBalcony = false, TypeId = 1 },
                new { Id = 2, RoomNumber = "102", Floor = 1, HasBalcony = true, TypeId = 2 },
                new { Id = 3, RoomNumber = "201", Floor = 2, HasBalcony = false, TypeId = 3 },
                new { Id = 4, RoomNumber = "202", Floor = 2, HasBalcony = true, TypeId = 4 },
                new { Id = 5, RoomNumber = "301", Floor = 3, HasBalcony = false, TypeId = 5 },
                new { Id = 6, RoomNumber = "302", Floor = 3, HasBalcony = true, TypeId = 6 },
                new { Id = 7, RoomNumber = "401", Floor = 4, HasBalcony = false, TypeId = 7 },
                new { Id = 8, RoomNumber = "402", Floor = 4, HasBalcony = true, TypeId = 8 },
                new { Id = 9, RoomNumber = "501", Floor = 5, HasBalcony = false, TypeId = 9 },
                new { Id = 10, RoomNumber = "502", Floor = 5, HasBalcony = true, TypeId = 10 });
        });

        modelBuilder.Entity("Hotel.Domain.Models.Booking", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("integer")
                .HasAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            b.Property<DateTime>("CheckInDate").HasColumnType("date");
            b.Property<int>("Nights").HasColumnType("integer");
            b.Property<int>("ClientId").HasColumnType("integer");
            b.Property<int>("RoomId").HasColumnType("integer");

            b.HasKey("Id");
            b.HasIndex("ClientId");
            b.HasIndex("RoomId");
            b.ToTable("Bookings");

            b.HasData(
                new { Id = 1, ClientId = 1, RoomId = 1, CheckInDate = new DateTime(2025, 3, 8), Nights = 5 },
                new { Id = 2, ClientId = 2, RoomId = 6, CheckInDate = new DateTime(2025, 3, 9), Nights = 3 },
                new { Id = 3, ClientId = 1, RoomId = 1, CheckInDate = new DateTime(2025, 1, 10), Nights = 2 },
                new { Id = 4, ClientId = 3, RoomId = 1, CheckInDate = new DateTime(2025, 2, 15), Nights = 4 },
                new { Id = 5, ClientId = 4, RoomId = 2, CheckInDate = new DateTime(2025, 1, 20), Nights = 3 },
                new { Id = 6, ClientId = 5, RoomId = 2, CheckInDate = new DateTime(2025, 2, 25), Nights = 1 },
                new { Id = 7, ClientId = 6, RoomId = 3, CheckInDate = new DateTime(2025, 1, 5), Nights = 7 },
                new { Id = 8, ClientId = 7, RoomId = 3, CheckInDate = new DateTime(2025, 2, 5), Nights = 2 },
                new { Id = 9, ClientId = 8, RoomId = 4, CheckInDate = new DateTime(2025, 1, 15), Nights = 1 },
                new { Id = 10, ClientId = 9, RoomId = 5, CheckInDate = new DateTime(2025, 2, 20), Nights = 6 },
                new { Id = 11, ClientId = 10, RoomId = 7, CheckInDate = new DateTime(2025, 1, 25), Nights = 10 },
                new { Id = 12, ClientId = 3, RoomId = 8, CheckInDate = new DateTime(2025, 2, 10), Nights = 4 },
                new { Id = 13, ClientId = 4, RoomId = 9, CheckInDate = new DateTime(2025, 1, 30), Nights = 2 });
        });

        modelBuilder.Entity("Hotel.Domain.Models.Room", b =>
        {
            b.HasOne("Hotel.Domain.Models.RoomType", "Type")
                .WithMany()
                .HasForeignKey("TypeId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            b.Navigation("Type");
        });

        modelBuilder.Entity("Hotel.Domain.Models.Booking", b =>
        {
            b.HasOne("Hotel.Domain.Models.Client", "Client")
                .WithMany()
                .HasForeignKey("ClientId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            b.HasOne("Hotel.Domain.Models.Room", "Room")
                .WithMany()
                .HasForeignKey("RoomId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            b.Navigation("Client");
            b.Navigation("Room");
        });
    }
}
