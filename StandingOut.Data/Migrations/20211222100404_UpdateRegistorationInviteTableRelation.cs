using Microsoft.EntityFrameworkCore.Migrations;

namespace StandingOut.Data.Migrations
{
    public partial class UpdateRegistorationInviteTableRelation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "RegistorationInvites",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RegistorationInvites_UserId",
                table: "RegistorationInvites",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_RegistorationInvites_AspNetUsers_UserId",
                table: "RegistorationInvites",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RegistorationInvites_AspNetUsers_UserId",
                table: "RegistorationInvites");

            migrationBuilder.DropIndex(
                name: "IX_RegistorationInvites_UserId",
                table: "RegistorationInvites");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "RegistorationInvites",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);
        }
    }
}
