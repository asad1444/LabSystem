using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eadministration.Migrations
{
    /// <inheritdoc />
    public partial class newproperyaddedinmodel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LabRequests_Labs_LabId",
                table: "LabRequests");

            migrationBuilder.RenameColumn(
                name: "LabId",
                table: "LabRequests",
                newName: "DepartmentId");

            migrationBuilder.RenameIndex(
                name: "IX_LabRequests_LabId",
                table: "LabRequests",
                newName: "IX_LabRequests_DepartmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_LabRequests_Departments_DepartmentId",
                table: "LabRequests",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LabRequests_Departments_DepartmentId",
                table: "LabRequests");

            migrationBuilder.RenameColumn(
                name: "DepartmentId",
                table: "LabRequests",
                newName: "LabId");

            migrationBuilder.RenameIndex(
                name: "IX_LabRequests_DepartmentId",
                table: "LabRequests",
                newName: "IX_LabRequests_LabId");

            migrationBuilder.AddForeignKey(
                name: "FK_LabRequests_Labs_LabId",
                table: "LabRequests",
                column: "LabId",
                principalTable: "Labs",
                principalColumn: "LabId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
