using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class Create_Websites_Table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InvolvedCompany_Companies_CompanyId",
                table: "InvolvedCompany");

            migrationBuilder.DropForeignKey(
                name: "FK_InvolvedCompany_Games_GameId",
                table: "InvolvedCompany");

            migrationBuilder.DropPrimaryKey(
                name: "PK_InvolvedCompany",
                table: "InvolvedCompany");

            migrationBuilder.RenameTable(
                name: "InvolvedCompany",
                newName: "InvolvedCompanies");

            migrationBuilder.RenameIndex(
                name: "IX_InvolvedCompany_GameId",
                table: "InvolvedCompanies",
                newName: "IX_InvolvedCompanies_GameId");

            migrationBuilder.RenameIndex(
                name: "IX_InvolvedCompany_CompanyId",
                table: "InvolvedCompanies",
                newName: "IX_InvolvedCompanies_CompanyId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_InvolvedCompanies",
                table: "InvolvedCompanies",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "AssociatedWebsites",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IgdbId = table.Column<long>(type: "bigint", nullable: true),
                    Trusted = table.Column<bool>(type: "boolean", nullable: false),
                    Url = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                    TypeId = table.Column<long>(type: "bigint", nullable: true),
                    GameId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssociatedWebsites", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssociatedWebsites_Games_GameId",
                        column: x => x.GameId,
                        principalTable: "Games",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AssociatedWebsites_GameId",
                table: "AssociatedWebsites",
                column: "GameId");

            migrationBuilder.AddForeignKey(
                name: "FK_InvolvedCompanies_Companies_CompanyId",
                table: "InvolvedCompanies",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InvolvedCompanies_Games_GameId",
                table: "InvolvedCompanies",
                column: "GameId",
                principalTable: "Games",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InvolvedCompanies_Companies_CompanyId",
                table: "InvolvedCompanies");

            migrationBuilder.DropForeignKey(
                name: "FK_InvolvedCompanies_Games_GameId",
                table: "InvolvedCompanies");

            migrationBuilder.DropTable(
                name: "AssociatedWebsites");

            migrationBuilder.DropPrimaryKey(
                name: "PK_InvolvedCompanies",
                table: "InvolvedCompanies");

            migrationBuilder.RenameTable(
                name: "InvolvedCompanies",
                newName: "InvolvedCompany");

            migrationBuilder.RenameIndex(
                name: "IX_InvolvedCompanies_GameId",
                table: "InvolvedCompany",
                newName: "IX_InvolvedCompany_GameId");

            migrationBuilder.RenameIndex(
                name: "IX_InvolvedCompanies_CompanyId",
                table: "InvolvedCompany",
                newName: "IX_InvolvedCompany_CompanyId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_InvolvedCompany",
                table: "InvolvedCompany",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InvolvedCompany_Companies_CompanyId",
                table: "InvolvedCompany",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InvolvedCompany_Games_GameId",
                table: "InvolvedCompany",
                column: "GameId",
                principalTable: "Games",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
