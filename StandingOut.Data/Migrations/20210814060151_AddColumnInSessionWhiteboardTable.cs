using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace StandingOut.Data.Migrations
{
    public partial class AddColumnInSessionWhiteboardTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FileType",
                table: "SessionWhiteBoards",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PageNo",
                table: "SessionWhiteBoards",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ParentWhiteboardId",
                table: "SessionWhiteBoards",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileType",
                table: "SessionWhiteBoards");

            migrationBuilder.DropColumn(
                name: "PageNo",
                table: "SessionWhiteBoards");

            migrationBuilder.DropColumn(
                name: "ParentWhiteboardId",
                table: "SessionWhiteBoards");
        }
    }
}
