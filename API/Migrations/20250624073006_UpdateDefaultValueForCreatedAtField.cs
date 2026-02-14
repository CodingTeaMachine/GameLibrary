using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDefaultValueForCreatedAtField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "LibraryProviderConnections",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValue: new DateTime(2025, 6, 24, 7, 28, 28, 288, DateTimeKind.Utc).AddTicks(641));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "LibraryProviderConnections",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(2025, 6, 24, 7, 28, 28, 288, DateTimeKind.Utc).AddTicks(641),
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");
        }
    }
}
