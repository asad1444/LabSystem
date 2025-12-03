using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eadministration.Migrations
{
    /// <inheritdoc />
    public partial class labupdatehogya : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AssignedRole",
                table: "Equipment",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Equipment_AssignedRole",
                table: "Equipment",
                column: "AssignedRole");

            migrationBuilder.AddForeignKey(
                name: "FK_Equipment_AspNetRoles_AssignedRole",
                table: "Equipment",
                column: "AssignedRole",
                principalTable: "AspNetRoles",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Equipment_AspNetRoles_AssignedRole",
                table: "Equipment");

            migrationBuilder.DropIndex(
                name: "IX_Equipment_AssignedRole",
                table: "Equipment");

            migrationBuilder.DropColumn(
                name: "AssignedRole",
                table: "Equipment");
        }
    }
}
