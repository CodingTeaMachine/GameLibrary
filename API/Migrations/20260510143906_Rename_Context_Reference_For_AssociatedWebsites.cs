using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class Rename_Context_Reference_For_AssociatedWebsites : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssociatedWebsites_Games_GameId",
                table: "AssociatedWebsites");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AssociatedWebsites",
                table: "AssociatedWebsites");

            migrationBuilder.RenameTable(
                name: "AssociatedWebsites",
                newName: "GameWebsites");

            migrationBuilder.RenameIndex(
                name: "IX_AssociatedWebsites_GameId",
                table: "GameWebsites",
                newName: "IX_Websites_GameId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Websites",
                table: "GameWebsites",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Websites_Games_GameId",
                table: "GameWebsites",
                column: "GameId",
                principalTable: "Games",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Websites_Games_GameId",
                table: "GameWebsites");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Websites",
                table: "GameWebsites");

            migrationBuilder.RenameTable(
                name: "GameWebsites",
                newName: "AssociatedWebsites");

            migrationBuilder.RenameIndex(
                name: "IX_Websites_GameId",
                table: "AssociatedWebsites",
                newName: "IX_AssociatedWebsites_GameId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AssociatedWebsites",
                table: "AssociatedWebsites",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AssociatedWebsites_Games_GameId",
                table: "AssociatedWebsites",
                column: "GameId",
                principalTable: "Games",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
