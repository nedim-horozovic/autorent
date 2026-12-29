using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AutoRent.Services.Migrations
{
    /// <inheritdoc />
    public partial class AddDamageReportAssignment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AssignedToUserId",
                table: "DamageReports",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DamageReports_AssignedToUserId",
                table: "DamageReports",
                column: "AssignedToUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_DamageReports_Users_AssignedToUserId",
                table: "DamageReports",
                column: "AssignedToUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DamageReports_Users_AssignedToUserId",
                table: "DamageReports");

            migrationBuilder.DropIndex(
                name: "IX_DamageReports_AssignedToUserId",
                table: "DamageReports");

            migrationBuilder.DropColumn(
                name: "AssignedToUserId",
                table: "DamageReports");
        }
    }
}
