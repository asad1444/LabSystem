using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eadministration.Migrations
{
    /// <inheritdoc />
    public partial class changeproperynameupdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Compleens_EquipmentId",
                table: "Compleens");

            migrationBuilder.AddColumn<int>(
                name: "ComplaintId",
                table: "Equipment",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Compleens_EquipmentId",
                table: "Compleens",
                column: "EquipmentId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Compleens_EquipmentId",
                table: "Compleens");

            migrationBuilder.DropColumn(
                name: "ComplaintId",
                table: "Equipment");

            migrationBuilder.CreateIndex(
                name: "IX_Compleens_EquipmentId",
                table: "Compleens",
                column: "EquipmentId");
        }
    }
}
