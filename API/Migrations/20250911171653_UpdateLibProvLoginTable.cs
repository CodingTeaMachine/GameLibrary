using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateLibProvLoginTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExpiresAt",
                table: "LibraryProviderConnections");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "LibraryProviders",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Token",
                table: "LibraryProviderConnections",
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
                table: "LibraryProviderConnections");

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpiresAt",
                table: "LibraryProviderConnections",
                type: "timestamp with time zone",
                nullable: true);
        }
    }
}
