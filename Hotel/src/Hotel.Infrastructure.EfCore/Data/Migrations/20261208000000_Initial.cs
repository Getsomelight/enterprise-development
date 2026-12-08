using System;
using Hotel.Infrastructure.EfCore.Data;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Hotel.Infrastructure.EfCore.Data.Migrations;

/// <inheritdoc />
public partial class Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Clients",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                PassportNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                FullName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                BirthDate = table.Column<DateTime>(type: "date", nullable: false),
                Citizenship = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Clients", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "RoomTypes",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Category = table.Column<int>(type: "integer", nullable: false),
                Area = table.Column<double>(type: "double precision", nullable: false),
                BedCount = table.Column<int>(type: "integer", nullable: false),
                HasBathroom = table.Column<bool>(type: "boolean", nullable: false),
                PricePerNight = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RoomTypes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Rooms",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                RoomNumber = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                Floor = table.Column<int>(type: "integer", nullable: false),
                HasBalcony = table.Column<bool>(type: "boolean", nullable: false),
                TypeId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Rooms", x => x.Id);
                table.ForeignKey(
                    name: "FK_Rooms_RoomTypes_TypeId",
                    column: x => x.TypeId,
                    principalTable: "RoomTypes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Bookings",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CheckInDate = table.Column<DateTime>(type: "date", nullable: false),
                Nights = table.Column<int>(type: "integer", nullable: false),
                ClientId = table.Column<int>(type: "integer", nullable: false),
                RoomId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Bookings", x => x.Id);
                table.ForeignKey(
                    name: "FK_Bookings_Clients_ClientId",
                    column: x => x.ClientId,
                    principalTable: "Clients",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Bookings_Rooms_RoomId",
                    column: x => x.RoomId,
                    principalTable: "Rooms",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.InsertData(
            table: "Clients",
            columns: new[] { "Id", "PassportNumber", "FullName", "BirthDate", "Citizenship" },
            values: new object[,]
            {
                { 1, "4510 123456", "Алексеев Алексей Алексеевич", new DateTime(1980, 5, 12), "РФ" },
                { 2, "4511 234567", "Борисов Борис Борисович", new DateTime(1992, 8, 23), "РФ" },
                { 3, "4512 345678", "Волкова Виктория Владимировна", new DateTime(1988, 11, 3), "РФ" },
                { 4, "4513 456789", "Григорьев Григорий Григорьевич", new DateTime(1975, 2, 14), "РФ" },
                { 5, "4514 567890", "Дмитриева Дарья Дмитриевна", new DateTime(1995, 7, 30), "РФ" },
                { 6, "4515 678901", "Егоров Егор Егорович", new DateTime(1983, 9, 15), "РФ" },
                { 7, "4516 789012", "Жукова Жанна Жановна", new DateTime(1990, 12, 5), "РФ" },
                { 8, "4517 890123", "Зайцев Захар Захарович", new DateTime(1979, 4, 18), "РФ" },
                { 9, "4518 901234", "Иванова Ирина Игоревна", new DateTime(1998, 1, 22), "РФ" },
                { 10, "4519 012345", "Козлов Константин Кириллович", new DateTime(1986, 6, 9), "РФ" }
            });

        migrationBuilder.InsertData(
            table: "RoomTypes",
            columns: new[] { "Id", "Category", "Area", "BedCount", "HasBathroom", "PricePerNight" },
            values: new object[,]
            {
                { 1, 0, 14.0, 1, true, 1200m },
                { 2, 1, 20.0, 2, true, 2200m },
                { 3, 2, 35.0, 2, true, 4500m },
                { 4, 3, 55.0, 3, true, 7500m },
                { 5, 0, 10.0, 1, true, 800m },
                { 6, 1, 24.0, 2, true, 2800m },
                { 7, 2, 45.0, 3, true, 6000m },
                { 8, 1, 18.0, 1, true, 1900m },
                { 9, 0, 16.0, 2, true, 1600m },
                { 10, 2, 50.0, 4, true, 8000m }
            });

        migrationBuilder.InsertData(
            table: "Rooms",
            columns: new[] { "Id", "RoomNumber", "Floor", "HasBalcony", "TypeId" },
            values: new object[,]
            {
                { 1, "101", 1, false, 1 },
                { 2, "102", 1, true, 2 },
                { 3, "201", 2, false, 3 },
                { 4, "202", 2, true, 4 },
                { 5, "301", 3, false, 5 },
                { 6, "302", 3, true, 6 },
                { 7, "401", 4, false, 7 },
                { 8, "402", 4, true, 8 },
                { 9, "501", 5, false, 9 },
                { 10, "502", 5, true, 10 }
            });

        migrationBuilder.InsertData(
            table: "Bookings",
            columns: new[] { "Id", "ClientId", "RoomId", "CheckInDate", "Nights" },
            values: new object[,]
            {
                { 1, 1, 1, new DateTime(2025, 3, 8), 5 },
                { 2, 2, 6, new DateTime(2025, 3, 9), 3 },
                { 3, 1, 1, new DateTime(2025, 1, 10), 2 },
                { 4, 3, 1, new DateTime(2025, 2, 15), 4 },
                { 5, 4, 2, new DateTime(2025, 1, 20), 3 },
                { 6, 5, 2, new DateTime(2025, 2, 25), 1 },
                { 7, 6, 3, new DateTime(2025, 1, 5), 7 },
                { 8, 7, 3, new DateTime(2025, 2, 5), 2 },
                { 9, 8, 4, new DateTime(2025, 1, 15), 1 },
                { 10, 9, 5, new DateTime(2025, 2, 20), 6 },
                { 11, 10, 7, new DateTime(2025, 1, 25), 10 },
                { 12, 3, 8, new DateTime(2025, 2, 10), 4 },
                { 13, 4, 9, new DateTime(2025, 1, 30), 2 }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Clients_PassportNumber",
            table: "Clients",
            column: "PassportNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Rooms_RoomNumber",
            table: "Rooms",
            column: "RoomNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Rooms_TypeId",
            table: "Rooms",
            column: "TypeId");

        migrationBuilder.CreateIndex(
            name: "IX_Bookings_ClientId",
            table: "Bookings",
            column: "ClientId");

        migrationBuilder.CreateIndex(
            name: "IX_Bookings_RoomId",
            table: "Bookings",
            column: "RoomId");

        // PostgreSQL не сдвигает identity sequence после вставки заданных ID через HasData.
        // Синхронизируем последовательности, чтобы первый новый объект получил ID = MAX(ID) + 1.
        migrationBuilder.Sql("""
            SELECT setval(pg_get_serial_sequence('"Clients"', 'Id'),
                COALESCE((SELECT MAX("Id") FROM "Clients"), 1),
                EXISTS (SELECT 1 FROM "Clients"));
            SELECT setval(pg_get_serial_sequence('"RoomTypes"', 'Id'),
                COALESCE((SELECT MAX("Id") FROM "RoomTypes"), 1),
                EXISTS (SELECT 1 FROM "RoomTypes"));
            SELECT setval(pg_get_serial_sequence('"Rooms"', 'Id'),
                COALESCE((SELECT MAX("Id") FROM "Rooms"), 1),
                EXISTS (SELECT 1 FROM "Rooms"));
            SELECT setval(pg_get_serial_sequence('"Bookings"', 'Id'),
                COALESCE((SELECT MAX("Id") FROM "Bookings"), 1),
                EXISTS (SELECT 1 FROM "Bookings"));
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Bookings");
        migrationBuilder.DropTable(name: "Rooms");
        migrationBuilder.DropTable(name: "Clients");
        migrationBuilder.DropTable(name: "RoomTypes");
    }
}
