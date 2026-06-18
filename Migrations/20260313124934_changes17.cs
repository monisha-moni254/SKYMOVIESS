using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SKYMOVIESS.Migrations
{
    /// <inheritdoc />
    public partial class changes17 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Shows_Movies_MovieDetailMovieId",
                table: "Shows");

            migrationBuilder.DropForeignKey(
                name: "FK_Shows_Movies_MovieId",
                table: "Shows");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Shows",
                table: "Shows");

            migrationBuilder.RenameTable(
                name: "Shows",
                newName: "Shows1");

            migrationBuilder.RenameIndex(
                name: "IX_Shows_MovieId",
                table: "Shows1",
                newName: "IX_Shows1_MovieId");

            migrationBuilder.RenameIndex(
                name: "IX_Shows_MovieDetailMovieId",
                table: "Shows1",
                newName: "IX_Shows1_MovieDetailMovieId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Shows1",
                table: "Shows1",
                column: "ShowId");

            migrationBuilder.AddForeignKey(
                name: "FK_Shows1_Movies_MovieDetailMovieId",
                table: "Shows1",
                column: "MovieDetailMovieId",
                principalTable: "Movies",
                principalColumn: "MovieId");

            migrationBuilder.AddForeignKey(
                name: "FK_Shows1_Movies_MovieId",
                table: "Shows1",
                column: "MovieId",
                principalTable: "Movies",
                principalColumn: "MovieId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Shows1_Movies_MovieDetailMovieId",
                table: "Shows1");

            migrationBuilder.DropForeignKey(
                name: "FK_Shows1_Movies_MovieId",
                table: "Shows1");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Shows1",
                table: "Shows1");

            migrationBuilder.RenameTable(
                name: "Shows1",
                newName: "Shows");

            migrationBuilder.RenameIndex(
                name: "IX_Shows1_MovieId",
                table: "Shows",
                newName: "IX_Shows_MovieId");

            migrationBuilder.RenameIndex(
                name: "IX_Shows1_MovieDetailMovieId",
                table: "Shows",
                newName: "IX_Shows_MovieDetailMovieId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Shows",
                table: "Shows",
                column: "ShowId");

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
    }
}
