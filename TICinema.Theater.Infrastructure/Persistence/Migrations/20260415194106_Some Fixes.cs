using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TICinema.Theater.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SomeFixes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HallEntity_Theaters_TheaterId",
                table: "HallEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_SeatEntity_HallEntity_HallId",
                table: "SeatEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_SeatEntity_Theaters_TheaterEntityId",
                table: "SeatEntity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SeatEntity",
                table: "SeatEntity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_HallEntity",
                table: "HallEntity");

            migrationBuilder.RenameTable(
                name: "SeatEntity",
                newName: "Seats");

            migrationBuilder.RenameTable(
                name: "HallEntity",
                newName: "Halls");

            migrationBuilder.RenameIndex(
                name: "IX_SeatEntity_TheaterEntityId",
                table: "Seats",
                newName: "IX_Seats_TheaterEntityId");

            migrationBuilder.RenameIndex(
                name: "IX_SeatEntity_HallId_Row_Number",
                table: "Seats",
                newName: "IX_Seats_HallId_Row_Number");

            migrationBuilder.RenameIndex(
                name: "IX_HallEntity_TheaterId",
                table: "Halls",
                newName: "IX_Halls_TheaterId");

            migrationBuilder.AlterColumn<int>(
                name: "Price",
                table: "Seats",
                type: "integer",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Seats",
                table: "Seats",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Halls",
                table: "Halls",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Halls_Theaters_TheaterId",
                table: "Halls",
                column: "TheaterId",
                principalTable: "Theaters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Seats_Halls_HallId",
                table: "Seats",
                column: "HallId",
                principalTable: "Halls",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Seats_Theaters_TheaterEntityId",
                table: "Seats",
                column: "TheaterEntityId",
                principalTable: "Theaters",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Halls_Theaters_TheaterId",
                table: "Halls");

            migrationBuilder.DropForeignKey(
                name: "FK_Seats_Halls_HallId",
                table: "Seats");

            migrationBuilder.DropForeignKey(
                name: "FK_Seats_Theaters_TheaterEntityId",
                table: "Seats");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Seats",
                table: "Seats");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Halls",
                table: "Halls");

            migrationBuilder.RenameTable(
                name: "Seats",
                newName: "SeatEntity");

            migrationBuilder.RenameTable(
                name: "Halls",
                newName: "HallEntity");

            migrationBuilder.RenameIndex(
                name: "IX_Seats_TheaterEntityId",
                table: "SeatEntity",
                newName: "IX_SeatEntity_TheaterEntityId");

            migrationBuilder.RenameIndex(
                name: "IX_Seats_HallId_Row_Number",
                table: "SeatEntity",
                newName: "IX_SeatEntity_HallId_Row_Number");

            migrationBuilder.RenameIndex(
                name: "IX_Halls_TheaterId",
                table: "HallEntity",
                newName: "IX_HallEntity_TheaterId");

            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                table: "SeatEntity",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AddPrimaryKey(
                name: "PK_SeatEntity",
                table: "SeatEntity",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_HallEntity",
                table: "HallEntity",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_HallEntity_Theaters_TheaterId",
                table: "HallEntity",
                column: "TheaterId",
                principalTable: "Theaters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SeatEntity_HallEntity_HallId",
                table: "SeatEntity",
                column: "HallId",
                principalTable: "HallEntity",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SeatEntity_Theaters_TheaterEntityId",
                table: "SeatEntity",
                column: "TheaterEntityId",
                principalTable: "Theaters",
                principalColumn: "Id");
        }
    }
}
