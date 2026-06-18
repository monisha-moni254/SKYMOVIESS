using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SKYMOVIESS.Migrations
{
    /// <inheritdoc />
    public partial class changes11 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Shows_Movies_MovieDetailsMovieId",
                table: "Shows");

            migrationBuilder.DropIndex(
                name: "IX_Shows_MovieDetailsMovieId",
                table: "Shows");

            migrationBuilder.DropColumn(
                name: "MovieDetailsMovieId",
                table: "Shows");

            migrationBuilder.AddColumn<int>(
                name: "MovieDetailMovieId",
                table: "Shows",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Shows_MovieDetailMovieId",
                table: "Shows",
                column: "MovieDetailMovieId");

            migrationBuilder.CreateIndex(
                name: "IX_Shows_MovieId",
                table: "Shows",
                column: "MovieId");

            migrationBuilder.AddForeignKey(
                name: "FK_Shows_Movies_MovieDetailMovieId",
                table: "Shows",
                column: "MovieDetailMovieId",
                principalTable: "Movies",
                principalColumn: "MovieId");

            migrationBuilder.AddForeignKey(
                name: "FK_Shows_Movies_MovieId",
                table: "Shows",
                column: "MovieId",
                principalTable: "Movies",
                principalColumn: "MovieId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Shows_Movies_MovieDetailMovieId",
                table: "Shows");

            migrationBuilder.DropForeignKey(
                name: "FK_Shows_Movies_MovieId",
                table: "Shows");

            migrationBuilder.DropIndex(
                name: "IX_Shows_MovieDetailMovieId",
                table: "Shows");

            migrationBuilder.DropIndex(
                name: "IX_Shows_MovieId",
                table: "Shows");

            migrationBuilder.DropColumn(
                name: "MovieDetailMovieId",
                table: "Shows");

            migrationBuilder.AddColumn<int>(
                name: "MovieDetailsMovieId",
                table: "Shows",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Shows_MovieDetailsMovieId",
                table: "Shows",
                column: "MovieDetailsMovieId");

            migrationBuilder.AddForeignKey(
                name: "FK_Shows_Movies_MovieDetailsMovieId",
                table: "Shows",
                column: "MovieDetailsMovieId",
                principalTable: "Movies",
                principalColumn: "MovieId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
