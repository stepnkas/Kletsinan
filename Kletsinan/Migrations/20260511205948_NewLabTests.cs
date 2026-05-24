using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kletsinan.Migrations
{
    /// <inheritdoc />
    public partial class NewLabTests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsCategory",
                table: "LabTests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Level",
                table: "LabTests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<long>(
                name: "ParentId",
                table: "LabTests",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "ParentName",
                table: "LabTests",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LabTests_ParentId",
                table: "LabTests",
                column: "ParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_LabTests_LabTests_ParentId",
                table: "LabTests",
                column: "ParentId",
                principalTable: "LabTests",
                principalColumn: "LabTestId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LabTests_LabTests_ParentId",
                table: "LabTests");

            migrationBuilder.DropIndex(
                name: "IX_LabTests_ParentId",
                table: "LabTests");

            migrationBuilder.DropColumn(
                name: "IsCategory",
                table: "LabTests");

            migrationBuilder.DropColumn(
                name: "Level",
                table: "LabTests");

            migrationBuilder.DropColumn(
                name: "ParentId",
                table: "LabTests");

            migrationBuilder.DropColumn(
                name: "ParentName",
                table: "LabTests");
        }
    }
}
