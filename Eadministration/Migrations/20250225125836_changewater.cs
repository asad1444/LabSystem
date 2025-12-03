using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eadministration.Migrations
{
    /// <inheritdoc />
    public partial class changewater : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Complaintss_AspNetUsers_UserId",
                table: "Complaintss");

            migrationBuilder.DropForeignKey(
                name: "FK_Complaintss_Equipment_EquipmentId",
                table: "Complaintss");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Complaintss",
                table: "Complaintss");

            migrationBuilder.RenameTable(
                name: "Complaintss",
                newName: "Compleens");

            migrationBuilder.RenameIndex(
                name: "IX_Complaintss_UserId",
                table: "Compleens",
                newName: "IX_Compleens_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Complaintss_EquipmentId",
                table: "Compleens",
                newName: "IX_Compleens_EquipmentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Compleens",
                table: "Compleens",
                column: "ComplaintId");

            migrationBuilder.AddForeignKey(
                name: "FK_Compleens_AspNetUsers_UserId",
                table: "Compleens",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Compleens_Equipment_EquipmentId",
                table: "Compleens",
                column: "EquipmentId",
                principalTable: "Equipment",
                principalColumn: "EquipmentId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Compleens_AspNetUsers_UserId",
                table: "Compleens");

            migrationBuilder.DropForeignKey(
                name: "FK_Compleens_Equipment_EquipmentId",
                table: "Compleens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Compleens",
                table: "Compleens");

            migrationBuilder.RenameTable(
                name: "Compleens",
                newName: "Complaintss");

            migrationBuilder.RenameIndex(
                name: "IX_Compleens_UserId",
                table: "Complaintss",
                newName: "IX_Complaintss_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Compleens_EquipmentId",
                table: "Complaintss",
                newName: "IX_Complaintss_EquipmentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Complaintss",
                table: "Complaintss",
                column: "ComplaintId");

            migrationBuilder.AddForeignKey(
                name: "FK_Complaintss_AspNetUsers_UserId",
                table: "Complaintss",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Complaintss_Equipment_EquipmentId",
                table: "Complaintss",
                column: "EquipmentId",
                principalTable: "Equipment",
                principalColumn: "EquipmentId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
