using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Samverket.Datalager.Migrations
{
    /// <inheritdoc />
    public partial class LäggTillAllaTabeller : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MedlemsNiva",
                table: "Medlemmar",
                newName: "MedlemsNivå");

            migrationBuilder.CreateTable(
                name: "Resurser",
                columns: table => new
                {
                    ResursId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Namn = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resurser", x => x.ResursId);
                });

            migrationBuilder.CreateTable(
                name: "Utrustning",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Namn = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Utrustning", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Resurser");

            migrationBuilder.DropTable(
                name: "Utrustning");

            migrationBuilder.RenameColumn(
                name: "MedlemsNivå",
                table: "Medlemmar",
                newName: "MedlemsNiva");
        }
    }
}
