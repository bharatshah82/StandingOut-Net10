using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace StandingOut.Data.Migrations
{
    public partial class AddSessionRequestTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SessionRequest",
                columns: table => new
                {
                    SessionRequestId = table.Column<Guid>(nullable: false),
                    CreatedBy = table.Column<string>(nullable: true),
                    ModifiedBy = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    Name = table.Column<string>(nullable: false),
                    Description = table.Column<string>(nullable: true),
                    RequestUserId = table.Column<string>(nullable: true),
                    TutorId = table.Column<Guid>(nullable: false),
                    CompanyId = table.Column<Guid>(nullable: true),
                    SubjectId = table.Column<Guid>(nullable: false),
                    StudyLevelId = table.Column<Guid>(nullable: false),
                    IsUnder18 = table.Column<bool>(nullable: false),
                    MaxClassSize = table.Column<int>(nullable: false),
                    RequiresGoogleAccount = table.Column<bool>(nullable: false),
                    InviteEmails = table.Column<string>(nullable: false),
                    RequestStatus = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SessionRequest", x => x.SessionRequestId);
                    table.ForeignKey(
                        name: "FK_SessionRequest_Companys_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companys",
                        principalColumn: "CompanyId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SessionRequest_AspNetUsers_RequestUserId",
                        column: x => x.RequestUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SessionRequest_StudyLevels_StudyLevelId",
                        column: x => x.StudyLevelId,
                        principalTable: "StudyLevels",
                        principalColumn: "StudyLevelId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SessionRequest_Subjects_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subjects",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SessionRequest_Tutors_TutorId",
                        column: x => x.TutorId,
                        principalTable: "Tutors",
                        principalColumn: "TutorId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SessionRequestTimeSlot",
                columns: table => new
                {
                    SessionRequestTimeSlotId = table.Column<Guid>(nullable: false),
                    CreatedBy = table.Column<string>(nullable: true),
                    ModifiedBy = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    SessionRequestId = table.Column<Guid>(nullable: false),
                    SlotNo = table.Column<int>(nullable: false),
                    StartDate = table.Column<DateTimeOffset>(nullable: false),
                    EndDate = table.Column<DateTimeOffset>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SessionRequestTimeSlot", x => x.SessionRequestTimeSlotId);
                    table.ForeignKey(
                        name: "FK_SessionRequestTimeSlot_SessionRequest_SessionRequestId",
                        column: x => x.SessionRequestId,
                        principalTable: "SessionRequest",
                        principalColumn: "SessionRequestId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SessionRequest_CompanyId",
                table: "SessionRequest",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_SessionRequest_IsDeleted",
                table: "SessionRequest",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_SessionRequest_RequestUserId",
                table: "SessionRequest",
                column: "RequestUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SessionRequest_StudyLevelId",
                table: "SessionRequest",
                column: "StudyLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_SessionRequest_SubjectId",
                table: "SessionRequest",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_SessionRequest_TutorId",
                table: "SessionRequest",
                column: "TutorId");

            migrationBuilder.CreateIndex(
                name: "IX_SessionRequestTimeSlot_SessionRequestId",
                table: "SessionRequestTimeSlot",
                column: "SessionRequestId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SessionRequestTimeSlot");

            migrationBuilder.DropTable(
                name: "SessionRequest");
        }
    }
}
