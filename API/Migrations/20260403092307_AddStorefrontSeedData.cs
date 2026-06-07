using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class AddStorefrontSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Storefronts",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "IsDeleted", "LibraryType", "Name", "UpdatedAt", "UrlName" },
                values: new object[,]
                {
                    { 2L, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 0, "GiantBomb", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "giant-bomb" },
                    { 3L, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 0, "GOG", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "gog" },
                    { 4L, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 0, "Youtube", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "youtube" },
                    { 5L, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 0, "Microsoft", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "microsoft" },
                    { 6L, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 0, "Apple", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "apple" },
                    { 7L, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 0, "Twitch", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "twitch" },
                    { 8L, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 0, "Android", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "android" },
                    { 9L, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 0, "Amazon", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "amazon" },
                    { 10L, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 0, "Amazon Luna", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "amazon-luna" },
                    { 11L, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 0, "Amazon ADG", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "amazon-adg" },
                    { 12L, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 0, "Epic Games Store", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "epic-games-store" },
                    { 13L, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 0, "Oculus", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "oculus" },
                    { 14L, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 0, "Utomik", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "utomik" },
                    { 15L, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 0, "Itchio", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "itchio" },
                    { 16L, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 0, "Xbox Marketplace", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "xbox-marketplace" },
                    { 17L, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 0, "Kartridge", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "kartridge" },
                    { 18L, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 0, "Playstation Store US", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "playstation-store-us" },
                    { 19L, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 0, "Focus Entertainment", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "focus-entertainment" },
                    { 20L, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 0, "Xbox Game Pass Ultimate Cloud", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "xbox-game-pass-ultimate-cloud" },
                    { 21L, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 0, "GameJolt", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "game-jolt" },
                    { 22L, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 0, "IGDB.Client", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "igdb" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Storefronts",
                keyColumn: "Id",
                keyValue: 2L);

            migrationBuilder.DeleteData(
                table: "Storefronts",
                keyColumn: "Id",
                keyValue: 3L);

            migrationBuilder.DeleteData(
                table: "Storefronts",
                keyColumn: "Id",
                keyValue: 4L);

            migrationBuilder.DeleteData(
                table: "Storefronts",
                keyColumn: "Id",
                keyValue: 5L);

            migrationBuilder.DeleteData(
                table: "Storefronts",
                keyColumn: "Id",
                keyValue: 6L);

            migrationBuilder.DeleteData(
                table: "Storefronts",
                keyColumn: "Id",
                keyValue: 7L);

            migrationBuilder.DeleteData(
                table: "Storefronts",
                keyColumn: "Id",
                keyValue: 8L);

            migrationBuilder.DeleteData(
                table: "Storefronts",
                keyColumn: "Id",
                keyValue: 9L);

            migrationBuilder.DeleteData(
                table: "Storefronts",
                keyColumn: "Id",
                keyValue: 10L);

            migrationBuilder.DeleteData(
                table: "Storefronts",
                keyColumn: "Id",
                keyValue: 11L);

            migrationBuilder.DeleteData(
                table: "Storefronts",
                keyColumn: "Id",
                keyValue: 12L);

            migrationBuilder.DeleteData(
                table: "Storefronts",
                keyColumn: "Id",
                keyValue: 13L);

            migrationBuilder.DeleteData(
                table: "Storefronts",
                keyColumn: "Id",
                keyValue: 14L);

            migrationBuilder.DeleteData(
                table: "Storefronts",
                keyColumn: "Id",
                keyValue: 15L);

            migrationBuilder.DeleteData(
                table: "Storefronts",
                keyColumn: "Id",
                keyValue: 16L);

            migrationBuilder.DeleteData(
                table: "Storefronts",
                keyColumn: "Id",
                keyValue: 17L);

            migrationBuilder.DeleteData(
                table: "Storefronts",
                keyColumn: "Id",
                keyValue: 18L);

            migrationBuilder.DeleteData(
                table: "Storefronts",
                keyColumn: "Id",
                keyValue: 19L);

            migrationBuilder.DeleteData(
                table: "Storefronts",
                keyColumn: "Id",
                keyValue: 20L);

            migrationBuilder.DeleteData(
                table: "Storefronts",
                keyColumn: "Id",
                keyValue: 21L);

            migrationBuilder.DeleteData(
                table: "Storefronts",
                keyColumn: "Id",
                keyValue: 22L);
        }
    }
}
