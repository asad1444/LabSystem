using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eadministration.Migrations
{
    /// <inheritdoc />
    public partial class newdatarev : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Complaints_AspNetUsers_UserId",
                table: "Complaints");

            migrationBuilder.DropForeignKey(
                name: "FK_Complaints_Equipment_EquipmentId",
                table: "Complaints");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Complaints",
                table: "Complaints");

            migrationBuilder.RenameTable(
                name: "Complaints",
                newName: "Complaintss");

            migrationBuilder.RenameIndex(
                name: "IX_Complaints_UserId",
                table: "Complaintss",
                newName: "IX_Complaintss_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Complaints_EquipmentId",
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                newName: "Complaints");

            migrationBuilder.RenameIndex(
                name: "IX_Complaintss_UserId",
                table: "Complaints",
                newName: "IX_Complaints_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Complaintss_EquipmentId",
                table: "Complaints",
                newName: "IX_Complaints_EquipmentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Complaints",
                table: "Complaints",
                column: "ComplaintId");

            migrationBuilder.AddForeignKey(
                name: "FK_Complaints_AspNetUsers_UserId",
                table: "Complaints",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Complaints_Equipment_EquipmentId",
                table: "Complaints",
                column: "EquipmentId",
                principalTable: "Equipment",
                principalColumn: "EquipmentId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
