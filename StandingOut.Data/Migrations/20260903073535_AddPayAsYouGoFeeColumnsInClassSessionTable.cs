using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace StandingOut.Data.Migrations
{
    public partial class AddPayAsYouGoFeeColumnsInClassSessionTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TotalMinute",
                table: "ClassSessions",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AttendeesCount",
                table: "ClassSessions",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TotalBillableMinutes",
                table: "ClassSessions",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
             name: "TierRate",
             table: "ClassSessions",
             nullable: false,
             defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalBillableAmount",
                table: "ClassSessions",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
              name: "IsPaid",
              table: "ClassSessions",
              nullable: false,
              defaultValue: false);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "PaymentCollectionDate",
                table: "ClassSessions",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AttendeesCount",
                table: "ClassSessions");

            migrationBuilder.DropColumn(
                name: "IsPaid",
                table: "ClassSessions");

            migrationBuilder.DropColumn(
                name: "PaymentCollectionDate",
                table: "ClassSessions");

            migrationBuilder.DropColumn(
                name: "TierRate",
                table: "ClassSessions");

            migrationBuilder.DropColumn(
                name: "TotalBillableAmount",
                table: "ClassSessions");

            migrationBuilder.DropColumn(
                name: "TotalBillableMinutes",
                table: "ClassSessions");

            migrationBuilder.DropColumn(
                name: "TotalMinute",
                table: "ClassSessions");
        }
    }
}
