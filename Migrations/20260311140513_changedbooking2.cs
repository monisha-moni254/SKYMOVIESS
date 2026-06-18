using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SKYMOVIESS.Migrations
{
    /// <inheritdoc />
    public partial class changedbooking2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Movies_MovieDetail1MovieId",
                table: "Bookings");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_MovieDetail1MovieId",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "MovieDetail1MovieId",
                table: "Bookings");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_MovieId",
                table: "Bookings",
                column: "MovieId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Movies_MovieId",
                table: "Bookings",
                column: "MovieId",
                principalTable: "Movies",
                principalColumn: "MovieId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Movies_MovieId",
                table: "Bookings");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_MovieId",
                table: "Bookings");

            migrationBuilder.AddColumn<int>(
                name: "MovieDetail1MovieId",
                table: "Bookings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_MovieDetail1MovieId",
                table: "Bookings",
                column: "MovieDetail1MovieId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Movies_MovieDetail1MovieId",
                table: "Bookings",
                column: "MovieDetail1MovieId",
                principalTable: "Movies",
                principalColumn: "MovieId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
