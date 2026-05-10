using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class Rename_Website_Table_To_GameWebsite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "WebsiteTypeId",
                table: "CompanyWebsites",
                newName: "TypeId");

            migrationBuilder.AlterColumn<long>(
                name: "TypeId",
                table: "CompanyWebsites",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "TypeId",
                table: "CompanyWebsites",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.RenameColumn(
                name: "TypeId",
                table: "CompanyWebsites",
                newName: "WebsiteTypeId");
        }
    }
}