using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TermProject.Migrations
{
    /// <inheritdoc />
    public partial class initialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Events",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SportActivity = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EquipmentType = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    EquipmentAmount = table.Column<double>(type: "float", nullable: true),
                    NumberOfPlayers = table.Column<int>(type: "int", nullable: true),
                    NumberOfTeams = table.Column<int>(type: "int", nullable: true),
                    Organizations = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PracticeTime = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Events", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "Id", "EquipmentAmount", "EquipmentType", "NumberOfPlayers", "NumberOfTeams", "Organizations", "PracticeTime", "SportActivity" },
                values: new object[,]
                {
                    { 1, 1000.0, "Skis, Helmut, Poles", 1, null, null, null, "Skiing" },
                    { 2, 2500.0, "Helmut, gloves, pads, stick, skates", 12, null, "NHL", 60m, "Hockey" },
                    { 3, 700.0, "Helmut, pads, cleates, Uniforms", 50, 32, null, null, "Football" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Events");
        }
    }
}
