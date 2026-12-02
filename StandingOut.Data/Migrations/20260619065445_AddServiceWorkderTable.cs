using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace StandingOut.Data.Migrations
{
    public partial class AddServiceWorkderTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ServiceWorkers",
                columns: table => new
                {
                    WorkerId = table.Column<Guid>(nullable: false),
                    CreatedBy = table.Column<string>(nullable: true),
                    ModifiedBy = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    WorkerName = table.Column<string>(nullable: false),
                    RunDay = table.Column<int>(nullable: false),
                    RunMonth = table.Column<int>(nullable: false),
                    RunYear = table.Column<int>(nullable: false),
                    Status = table.Column<string>(nullable: true),
                    StartedDate = table.Column<DateTimeOffset>(nullable: false),
                    CompletedDate = table.Column<DateTimeOffset>(nullable: true),
                    RetryCount = table.Column<int>(nullable: false),
                    ErrorMessage = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceWorkers", x => x.WorkerId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ServiceWorkers");
        }
    }
}
