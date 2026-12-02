using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace StandingOut.Data.Migrations
{
    public partial class AddAssessmentTablesWithFkRelation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "GoogleFilePermissions",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "AssessmentTag",
                columns: table => new
                {
                    AssessmentTagId = table.Column<Guid>(nullable: false),
                    CreatedBy = table.Column<string>(nullable: true),
                    ModifiedBy = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    ClassSessionId = table.Column<Guid>(nullable: false),
                    TutorUserId = table.Column<string>(nullable: false),
                    FolderName = table.Column<string>(maxLength: 50, nullable: false),
                    FileId = table.Column<string>(maxLength: 100, nullable: false),
                    DocumentTitle = table.Column<string>(maxLength: 250, nullable: false),
                    CourseCode = table.Column<string>(maxLength: 100, nullable: true),
                    ModuleLeader = table.Column<string>(maxLength: 100, nullable: true),
                    SharedDate = table.Column<DateTimeOffset>(nullable: false),
                    CompletionDate = table.Column<DateTimeOffset>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssessmentTag", x => x.AssessmentTagId);
                    table.ForeignKey(
                        name: "FK_AssessmentTag_ClassSessions_ClassSessionId",
                        column: x => x.ClassSessionId,
                        principalTable: "ClassSessions",
                        principalColumn: "ClassSessionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssessmentTag_AspNetUsers_TutorUserId",
                        column: x => x.TutorUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Assessment",
                columns: table => new
                {
                    AssessmentId = table.Column<Guid>(nullable: false),
                    CreatedBy = table.Column<string>(nullable: true),
                    ModifiedBy = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    ClassSessionId = table.Column<Guid>(nullable: false),
                    TutorUserId = table.Column<string>(nullable: false),
                    StudentUserId = table.Column<string>(nullable: false),
                    AssessmentTagId = table.Column<Guid>(nullable: false),
                    FileId = table.Column<string>(maxLength: 100, nullable: true),
                    AssessmentStatus = table.Column<int>(nullable: false),
                    SubmittedDate = table.Column<DateTimeOffset>(nullable: false),
                    Grade = table.Column<string>(maxLength: 50, nullable: true),
                    Mark = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Assessment", x => x.AssessmentId);
                    table.ForeignKey(
                        name: "FK_Assessment_AssessmentTag_AssessmentTagId",
                        column: x => x.AssessmentTagId,
                        principalTable: "AssessmentTag",
                        principalColumn: "AssessmentTagId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Assessment_ClassSessions_ClassSessionId",
                        column: x => x.ClassSessionId,
                        principalTable: "ClassSessions",
                        principalColumn: "ClassSessionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Assessment_AspNetUsers_StudentUserId",
                        column: x => x.StudentUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Assessment_AspNetUsers_TutorUserId",
                        column: x => x.TutorUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GoogleFilePermissions_ClassSessionId",
                table: "GoogleFilePermissions",
                column: "ClassSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_GoogleFilePermissions_UserId",
                table: "GoogleFilePermissions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Assessment_AssessmentTagId",
                table: "Assessment",
                column: "AssessmentTagId");

            migrationBuilder.CreateIndex(
                name: "IX_Assessment_ClassSessionId",
                table: "Assessment",
                column: "ClassSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_Assessment_IsDeleted",
                table: "Assessment",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Assessment_StudentUserId",
                table: "Assessment",
                column: "StudentUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Assessment_TutorUserId",
                table: "Assessment",
                column: "TutorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentTag_ClassSessionId",
                table: "AssessmentTag",
                column: "ClassSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentTag_IsDeleted",
                table: "AssessmentTag",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentTag_TutorUserId",
                table: "AssessmentTag",
                column: "TutorUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_GoogleFilePermissions_ClassSessions_ClassSessionId",
                table: "GoogleFilePermissions",
                column: "ClassSessionId",
                principalTable: "ClassSessions",
                principalColumn: "ClassSessionId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GoogleFilePermissions_AspNetUsers_UserId",
                table: "GoogleFilePermissions",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GoogleFilePermissions_ClassSessions_ClassSessionId",
                table: "GoogleFilePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_GoogleFilePermissions_AspNetUsers_UserId",
                table: "GoogleFilePermissions");

            migrationBuilder.DropTable(
                name: "Assessment");

            migrationBuilder.DropTable(
                name: "AssessmentTag");

            migrationBuilder.DropIndex(
                name: "IX_GoogleFilePermissions_ClassSessionId",
                table: "GoogleFilePermissions");

            migrationBuilder.DropIndex(
                name: "IX_GoogleFilePermissions_UserId",
                table: "GoogleFilePermissions");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "GoogleFilePermissions",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);
        }
    }
}
