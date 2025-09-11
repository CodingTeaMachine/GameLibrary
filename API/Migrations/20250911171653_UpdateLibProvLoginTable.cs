using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class UpdateLibProvLoginTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExpiresAt",
                table: "LibraryProviderLogins");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "LibraryProviders",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Token",
                table: "LibraryProviderLogins",
                type: "character varying(1024)",
                maxLength: 1024,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "LibraryProviders");

            migrationBuilder.DropColumn(
                name: "Token",
                table: "LibraryProviderLogins");

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpiresAt",
                table: "LibraryProviderLogins",
                type: "timestamp with time zone",
                nullable: true);
        }
    }
}
