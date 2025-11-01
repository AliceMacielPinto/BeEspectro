using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BeEspectro.Migrations
{
    /// <inheritdoc />
    public partial class AddPreDiagnosis : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HelpfulResources",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FormKey = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    Locale = table.Column<string>(type: "TEXT", maxLength: 8, nullable: false),
                    Title = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 400, nullable: false),
                    Url = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    DisplayOrder = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HelpfulResources", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PreDiagnosisQuestions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    HelpText = table.Column<string>(type: "TEXT", maxLength: 800, nullable: true),
                    Order = table.Column<int>(type: "INTEGER", nullable: false),
                    Category = table.Column<string>(type: "TEXT", maxLength: 60, nullable: true),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    FormKey = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    Locale = table.Column<string>(type: "TEXT", maxLength: 8, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PreDiagnosisQuestions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PreDiagnosisSubmissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    UserEmail = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    ScoreYes = table.Column<int>(type: "INTEGER", nullable: false),
                    TotalAnswered = table.Column<int>(type: "INTEGER", nullable: false),
                    Guidance = table.Column<string>(type: "TEXT", maxLength: 800, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PreDiagnosisSubmissions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ScreeningConsents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    ConsentedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    FormKey = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    Locale = table.Column<string>(type: "TEXT", maxLength: 8, nullable: false),
                    AcceptedPrivacy = table.Column<bool>(type: "INTEGER", nullable: false),
                    AgreedShareWithCircle = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScreeningConsents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ScreeningForms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Key = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    Title = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Locale = table.Column<string>(type: "TEXT", maxLength: 8, nullable: false),
                    AgeRange = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 400, nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    LegalNotice = table.Column<string>(type: "TEXT", maxLength: 800, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScreeningForms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ScreeningRecommendations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FormKey = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    Locale = table.Column<string>(type: "TEXT", maxLength: 8, nullable: false),
                    Level = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Title = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    Body = table.Column<string>(type: "TEXT", maxLength: 800, nullable: false),
                    LinkUrl = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    LinkLabel = table.Column<string>(type: "TEXT", maxLength: 120, nullable: true),
                    DisplayOrder = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScreeningRecommendations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ScreeningRules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FormKey = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    Locale = table.Column<string>(type: "TEXT", maxLength: 8, nullable: false),
                    MinScore = table.Column<int>(type: "INTEGER", nullable: false),
                    MaxScore = table.Column<int>(type: "INTEGER", nullable: false),
                    Level = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Guidance = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    DisplayOrder = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScreeningRules", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PreDiagnosisAnswers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SubmissionId = table.Column<int>(type: "INTEGER", nullable: false),
                    QuestionId = table.Column<int>(type: "INTEGER", nullable: false),
                    Value = table.Column<string>(type: "TEXT", maxLength: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PreDiagnosisAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PreDiagnosisAnswers_PreDiagnosisSubmissions_SubmissionId",
                        column: x => x.SubmissionId,
                        principalTable: "PreDiagnosisSubmissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HelpfulResources_FormKey_Locale_DisplayOrder",
                table: "HelpfulResources",
                columns: new[] { "FormKey", "Locale", "DisplayOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_PreDiagnosisAnswers_SubmissionId",
                table: "PreDiagnosisAnswers",
                column: "SubmissionId");

            migrationBuilder.CreateIndex(
                name: "IX_PreDiagnosisQuestions_FormKey_Locale_IsActive_Order",
                table: "PreDiagnosisQuestions",
                columns: new[] { "FormKey", "Locale", "IsActive", "Order" });

            migrationBuilder.CreateIndex(
                name: "IX_PreDiagnosisSubmissions_UserId_CreatedAt",
                table: "PreDiagnosisSubmissions",
                columns: new[] { "UserId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ScreeningConsents_UserId_FormKey_Locale",
                table: "ScreeningConsents",
                columns: new[] { "UserId", "FormKey", "Locale" });

            migrationBuilder.CreateIndex(
                name: "IX_ScreeningForms_Key_Locale_AgeRange_IsActive",
                table: "ScreeningForms",
                columns: new[] { "Key", "Locale", "AgeRange", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_ScreeningRecommendations_FormKey_Locale_Level_DisplayOrder",
                table: "ScreeningRecommendations",
                columns: new[] { "FormKey", "Locale", "Level", "DisplayOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_ScreeningRules_FormKey_Locale_MinScore_MaxScore",
                table: "ScreeningRules",
                columns: new[] { "FormKey", "Locale", "MinScore", "MaxScore" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HelpfulResources");

            migrationBuilder.DropTable(
                name: "PreDiagnosisAnswers");

            migrationBuilder.DropTable(
                name: "PreDiagnosisQuestions");

            migrationBuilder.DropTable(
                name: "ScreeningConsents");

            migrationBuilder.DropTable(
                name: "ScreeningForms");

            migrationBuilder.DropTable(
                name: "ScreeningRecommendations");

            migrationBuilder.DropTable(
                name: "ScreeningRules");

            migrationBuilder.DropTable(
                name: "PreDiagnosisSubmissions");
        }
    }
}
