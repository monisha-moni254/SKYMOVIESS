using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SKYMOVIESS.Migrations
{
    /// <inheritdoc />
    public partial class changes10 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Shows_Movies_MovieDetailMovieId",
                table: "Shows");

            migrationBuilder.RenameColumn(
                name: "MovieDetailMovieId",
                table: "Shows",
                newName: "MovieDetailsMovieId");

            migrationBuilder.RenameIndex(
                name: "IX_Shows_MovieDetailMovieId",
                table: "Shows",
                newName: "IX_Shows_MovieDetailsMovieId");

            migrationBuilder.AddForeignKey(
                name: "FK_Shows_Movies_MovieDetailsMovieId",
                table: "Shows",
                column: "MovieDetailsMovieId",
                principalTable: "Movies",
                principalColumn: "MovieId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Shows_Movies_MovieDetailsMovieId",
                table: "Shows");

            migrationBuilder.RenameColumn(
                name: "MovieDetailsMovieId",
                table: "Shows",
                newName: "MovieDetailMovieId");

            migrationBuilder.RenameIndex(
                name: "IX_Shows_MovieDetailsMovieId",
                table: "Shows",
                newName: "IX_Shows_MovieDetailMovieId");

            migrationBuilder.AddForeignKey(
                name: "FK_Shows_Movies_MovieDetailMovieId",
                table: "Shows",
                column: "MovieDetailMovieId",
                principalTable: "Movies",
                principalColumn: "MovieId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
