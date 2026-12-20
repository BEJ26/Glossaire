using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Glossaire.DAL.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Termes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TexteFr = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    TexteEn = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    DefinitionFr = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    DefinitionEn = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CategorieId = table.Column<int>(type: "int", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Origine = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Termes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Termes_Categories_CategorieId",
                        column: x => x.CategorieId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Nom" },
                values: new object[,]
                {
                    { 1, "Programmation" },
                    { 2, "Bases de données" },
                    { 3, "Réseaux" },
                    { 4, "Intelligence artificielle" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Nom",
                table: "Categories",
                column: "Nom",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Termes_CategorieId",
                table: "Termes",
                column: "CategorieId");

            migrationBuilder.CreateIndex(
                name: "IX_Termes_TexteFr_TexteEn",
                table: "Termes",
                columns: new[] { "TexteFr", "TexteEn" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Termes");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
