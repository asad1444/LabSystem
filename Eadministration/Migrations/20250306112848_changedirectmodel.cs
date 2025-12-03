using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eadministration.Migrations
{
    /// <inheritdoc />
    public partial class changedirectmodel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SoftwareId",
                table: "Softwares",
                newName: "Id");

            migrationBuilder.AlterColumn<string>(
                name: "SoftwareName",
                table: "Softwares",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddColumn<string>(
                name: "GuideLink",
                table: "Softwares",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GuideLink",
                table: "Softwares");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Softwares",
                newName: "SoftwareId");

            migrationBuilder.AlterColumn<string>(
                name: "SoftwareName",
                table: "Softwares",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }
    }
}
