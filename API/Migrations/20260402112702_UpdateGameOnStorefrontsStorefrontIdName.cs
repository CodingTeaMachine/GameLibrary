using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGameOnStorefrontsStorefrontIdName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "OutsideGameId",
                table: "GameOnStorefronts",
                newName: "StorefrontGameId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "StorefrontGameId",
                table: "GameOnStorefronts",
                newName: "OutsideGameId");
        }
    }
}
