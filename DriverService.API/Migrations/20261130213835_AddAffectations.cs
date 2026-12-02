using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DriverService.API.Migrations
{
    /// <inheritdoc />
    public partial class AddAffectations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Affectations",
                columns: table => new
                {
                    AffectationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    ConducteurId = table.Column<int>(type: "int", nullable: true),
                    Statut = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DateAffectation = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Affectations", x => x.AffectationId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Affectations_ConducteurId",
                table: "Affectations",
                column: "ConducteurId",
                unique: true,
                filter: "[Statut] = 'Active' AND [ConducteurId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Affectations_CourseId",
                table: "Affectations",
                column: "CourseId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Affectations");
        }
    }
}
