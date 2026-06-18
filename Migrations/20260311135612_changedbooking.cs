using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SKYMOVIESS.Migrations
{
    /// <inheritdoc />
    public partial class changedbooking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MovieDetailMovieId",
                table: "Bookings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MovieId",
                table: "Bookings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_MovieDetailMovieId",
                table: "Bookings",
                column: "MovieDetailMovieId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Movies_MovieDetailMovieId",
                table: "Bookings",
                column: "MovieDetailMovieId",
                principalTable: "Movies",
                principalColumn: "MovieId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Movies_MovieDetailMovieId",
                table: "Bookings");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_MovieDetailMovieId",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "MovieDetailMovieId",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "MovieId",
                table: "Bookings");
        }
    }
}
