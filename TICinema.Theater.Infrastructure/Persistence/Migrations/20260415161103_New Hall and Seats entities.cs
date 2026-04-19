using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TICinema.Theater.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class NewHallandSeatsentities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HallEntity",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    TheaterId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HallEntity", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HallEntity_Theaters_TheaterId",
                        column: x => x.TheaterId,
                        principalTable: "Theaters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SeatEntity",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Row = table.Column<int>(type: "integer", nullable: false),
                    Number = table.Column<int>(type: "integer", nullable: false),
                    X = table.Column<int>(type: "integer", nullable: false),
                    Y = table.Column<int>(type: "integer", nullable: false),
                    Type = table.Column<string>(type: "text", nullable: false),
                    Price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    HallId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TheaterEntityId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeatEntity", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SeatEntity_HallEntity_HallId",
                        column: x => x.HallId,
                        principalTable: "HallEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SeatEntity_Theaters_TheaterEntityId",
                        column: x => x.TheaterEntityId,
                        principalTable: "Theaters",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_HallEntity_TheaterId",
                table: "HallEntity",
                column: "TheaterId");

            migrationBuilder.CreateIndex(
                name: "IX_SeatEntity_HallId_Row_Number",
                table: "SeatEntity",
                columns: new[] { "HallId", "Row", "Number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SeatEntity_TheaterEntityId",
                table: "SeatEntity",
                column: "TheaterEntityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SeatEntity");

            migrationBuilder.DropTable(
                name: "HallEntity");
        }
    }
}
