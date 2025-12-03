using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BeEspectro.Migrations
{
    /// <inheritdoc />
    public partial class AddSOS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SosAlerts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserEmail = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Message = table.Column<string>(type: "TEXT", maxLength: 600, nullable: true),
                    Latitude = table.Column<double>(type: "REAL", nullable: true),
                    Longitude = table.Column<double>(type: "REAL", nullable: true),
                    AccuracyMeters = table.Column<double>(type: "REAL", nullable: true),
                    TriggerSource = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false, defaultValue: "longpress"),
                    ConfirmedByUser = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SosAlerts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SosContacts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserEmail = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Phone = table.Column<string>(type: "TEXT", maxLength: 40, nullable: true),
                    PreferredChannel = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false, defaultValue: "email"),
                    IsPrimary = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SosContacts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SosProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserEmail = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    DefaultMessage = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    FirstAidInstructions = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                    EnableVoiceActivation = table.Column<bool>(type: "INTEGER", nullable: false),
                    EnableLongPressActivation = table.Column<bool>(type: "INTEGER", nullable: false),
                    AllowOfflineQueue = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SosProfiles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SosAlertRecipients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SosAlertId = table.Column<int>(type: "INTEGER", nullable: false),
                    ContactName = table.Column<string>(type: "TEXT", maxLength: 120, nullable: true),
                    ContactEmail = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    ContactPhone = table.Column<string>(type: "TEXT", maxLength: 40, nullable: true),
                    Channel = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false, defaultValue: "email"),
                    DeliveryStatus = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false, defaultValue: "queued"),
                    DeliveryResponse = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    SentAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SosAlertRecipients", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SosAlertRecipients_SosAlerts_SosAlertId",
                        column: x => x.SosAlertId,
                        principalTable: "SosAlerts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "ForumCategories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 10, 22, 49, 41, 490, DateTimeKind.Utc).AddTicks(9722));

            migrationBuilder.UpdateData(
                table: "ForumCategories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 10, 22, 49, 41, 490, DateTimeKind.Utc).AddTicks(9727));

            migrationBuilder.UpdateData(
                table: "ForumCategories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 10, 22, 49, 41, 490, DateTimeKind.Utc).AddTicks(9729));

            migrationBuilder.UpdateData(
                table: "ForumCategories",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 10, 22, 49, 41, 490, DateTimeKind.Utc).AddTicks(9730));

            migrationBuilder.UpdateData(
                table: "ForumCategories",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 10, 22, 49, 41, 490, DateTimeKind.Utc).AddTicks(9732));

            migrationBuilder.CreateIndex(
                name: "IX_SosAlertRecipients_SosAlertId",
                table: "SosAlertRecipients",
                column: "SosAlertId");

            migrationBuilder.CreateIndex(
                name: "IX_SosAlerts_UserEmail_CreatedAt",
                table: "SosAlerts",
                columns: new[] { "UserEmail", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_SosContacts_UserEmail_IsActive",
                table: "SosContacts",
                columns: new[] { "UserEmail", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_SosProfiles_UserEmail",
                table: "SosProfiles",
                column: "UserEmail",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SosAlertRecipients");

            migrationBuilder.DropTable(
                name: "SosContacts");

            migrationBuilder.DropTable(
                name: "SosProfiles");

            migrationBuilder.DropTable(
                name: "SosAlerts");

            migrationBuilder.UpdateData(
                table: "ForumCategories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 10, 22, 14, 43, 500, DateTimeKind.Utc).AddTicks(5421));

            migrationBuilder.UpdateData(
                table: "ForumCategories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 10, 22, 14, 43, 500, DateTimeKind.Utc).AddTicks(5426));

            migrationBuilder.UpdateData(
                table: "ForumCategories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 10, 22, 14, 43, 500, DateTimeKind.Utc).AddTicks(5427));

            migrationBuilder.UpdateData(
                table: "ForumCategories",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 10, 22, 14, 43, 500, DateTimeKind.Utc).AddTicks(5429));

            migrationBuilder.UpdateData(
                table: "ForumCategories",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 10, 22, 14, 43, 500, DateTimeKind.Utc).AddTicks(5430));
        }
    }
}
