using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class Many_To_Single_Relation_On_Game_AgeRating : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AgeRatingGame");

            migrationBuilder.AddColumn<long>(
                name: "GameId",
                table: "AgeRatings",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_AgeRatings_GameId",
                table: "AgeRatings",
                column: "GameId");

            migrationBuilder.AddForeignKey(
                name: "FK_AgeRatings_Games_GameId",
                table: "AgeRatings",
                column: "GameId",
                principalTable: "Games",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AgeRatings_Games_GameId",
                table: "AgeRatings");

            migrationBuilder.DropIndex(
                name: "IX_AgeRatings_GameId",
                table: "AgeRatings");

            migrationBuilder.DropColumn(
                name: "GameId",
                table: "AgeRatings");

            migrationBuilder.CreateTable(
                name: "AgeRatingGame",
                columns: table => new
                {
                    AgeRatingsId = table.Column<long>(type: "bigint", nullable: false),
                    GamesId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AgeRatingGame", x => new { x.AgeRatingsId, x.GamesId });
                    table.ForeignKey(
                        name: "FK_AgeRatingGame_AgeRatings_AgeRatingsId",
                        column: x => x.AgeRatingsId,
                        principalTable: "AgeRatings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AgeRatingGame_Games_GamesId",
                        column: x => x.GamesId,
                        principalTable: "Games",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AgeRatingGame_GamesId",
                table: "AgeRatingGame",
                column: "GamesId");
        }
    }
}
