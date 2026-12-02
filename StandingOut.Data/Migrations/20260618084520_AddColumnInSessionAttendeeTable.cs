using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace StandingOut.Data.Migrations
{
    public partial class AddColumnInSessionAttendeeTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CompanyId",
                table: "SessionAttendees",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TutorId",
                table: "SessionAttendees",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "SessionAttendees");

            migrationBuilder.DropColumn(
                name: "TutorId",
                table: "SessionAttendees");
        }
    }
}
