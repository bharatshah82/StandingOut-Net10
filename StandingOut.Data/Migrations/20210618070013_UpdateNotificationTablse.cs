using Microsoft.EntityFrameworkCore.Migrations;

namespace StandingOut.Data.Migrations
{
    public partial class UpdateNotificationTablse : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionNotificationMessages_NotificationMessageId",
                table: "SubscriptionNotificationMessages",
                column: "NotificationMessageId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleTypeNotificationMessages_NotificationMessageId",
                table: "RoleTypeNotificationMessages",
                column: "NotificationMessageId");

            migrationBuilder.CreateIndex(
                name: "IX_PageNotificationMessages_NotificationMessageId",
                table: "PageNotificationMessages",
                column: "NotificationMessageId");

            migrationBuilder.AddForeignKey(
                name: "FK_PageNotificationMessages_NotificationMessages_NotificationMessageId",
                table: "PageNotificationMessages",
                column: "NotificationMessageId",
                principalTable: "NotificationMessages",
                principalColumn: "NotificationMessageId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RoleTypeNotificationMessages_NotificationMessages_NotificationMessageId",
                table: "RoleTypeNotificationMessages",
                column: "NotificationMessageId",
                principalTable: "NotificationMessages",
                principalColumn: "NotificationMessageId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SubscriptionNotificationMessages_NotificationMessages_NotificationMessageId",
                table: "SubscriptionNotificationMessages",
                column: "NotificationMessageId",
                principalTable: "NotificationMessages",
                principalColumn: "NotificationMessageId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PageNotificationMessages_NotificationMessages_NotificationMessageId",
                table: "PageNotificationMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_RoleTypeNotificationMessages_NotificationMessages_NotificationMessageId",
                table: "RoleTypeNotificationMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_SubscriptionNotificationMessages_NotificationMessages_NotificationMessageId",
                table: "SubscriptionNotificationMessages");

            migrationBuilder.DropIndex(
                name: "IX_SubscriptionNotificationMessages_NotificationMessageId",
                table: "SubscriptionNotificationMessages");

            migrationBuilder.DropIndex(
                name: "IX_RoleTypeNotificationMessages_NotificationMessageId",
                table: "RoleTypeNotificationMessages");

            migrationBuilder.DropIndex(
                name: "IX_PageNotificationMessages_NotificationMessageId",
                table: "PageNotificationMessages");
        }
    }
}
