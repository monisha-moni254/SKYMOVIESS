using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SKYMOVIESS.Migrations
{
    /// <inheritdoc />
    public partial class changedbooking1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Movies_MovieDetailMovieId",
                table: "Bookings");

            migrationBuilder.RenameColumn(
                name: "MovieDetailMovieId",
                table: "Bookings",
                newName: "MovieDetail1MovieId");

            migrationBuilder.RenameIndex(
                name: "IX_Bookings_MovieDetailMovieId",
                table: "Bookings",
                newName: "IX_Bookings_MovieDetail1MovieId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Movies_MovieDetail1MovieId",
                table: "Bookings",
                column: "MovieDetail1MovieId",
                principalTable: "Movies",
                principalColumn: "MovieId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Movies_MovieDetail1MovieId",
                table: "Bookings");

            migrationBuilder.RenameColumn(
                name: "MovieDetail1MovieId",
                table: "Bookings",
                newName: "MovieDetailMovieId");

            migrationBuilder.RenameIndex(
                name: "IX_Bookings_MovieDetail1MovieId",
                table: "Bookings",
                newName: "IX_Bookings_MovieDetailMovieId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Movies_MovieDetailMovieId",
                table: "Bookings",
                column: "MovieDetailMovieId",
                principalTable: "Movies",
                principalColumn: "MovieId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
