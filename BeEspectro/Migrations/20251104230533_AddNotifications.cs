using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BeEspectro.Migrations
{
    /// <inheritdoc />
    public partial class AddNotifications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ThreadSubscriptions_ThreadId",
                table: "ThreadSubscriptions");

            migrationBuilder.DropIndex(
                name: "IX_PostReports_PostId",
                table: "PostReports");

            migrationBuilder.DropIndex(
                name: "IX_PostReactions_PostId",
                table: "PostReactions");

            migrationBuilder.CreateTable(
                name: "ThreadVisits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ThreadId = table.Column<int>(type: "INTEGER", nullable: false),
                    UserEmail = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    LastSeenAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThreadVisits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThreadVisits_ForumThreads_ThreadId",
                        column: x => x.ThreadId,
                        principalTable: "ForumThreads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "ForumCategories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 23, 5, 32, 460, DateTimeKind.Utc).AddTicks(871));

            migrationBuilder.UpdateData(
                table: "ForumCategories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 23, 5, 32, 460, DateTimeKind.Utc).AddTicks(876));

            migrationBuilder.UpdateData(
                table: "ForumCategories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 23, 5, 32, 460, DateTimeKind.Utc).AddTicks(878));

            migrationBuilder.UpdateData(
                table: "ForumCategories",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 23, 5, 32, 460, DateTimeKind.Utc).AddTicks(879));

            migrationBuilder.UpdateData(
                table: "ForumCategories",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 23, 5, 32, 460, DateTimeKind.Utc).AddTicks(880));

            migrationBuilder.CreateIndex(
                name: "IX_ThreadSubscriptions_ThreadId_UserEmail",
                table: "ThreadSubscriptions",
                columns: new[] { "ThreadId", "UserEmail" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PostReports_PostId_ReporterEmail",
                table: "PostReports",
                columns: new[] { "PostId", "ReporterEmail" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PostReactions_PostId_UserEmail_Type",
                table: "PostReactions",
                columns: new[] { "PostId", "UserEmail", "Type" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ForumTags_Slug",
                table: "ForumTags",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ForumCategories_Slug",
                table: "ForumCategories",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThreadVisits_ThreadId_UserEmail",
                table: "ThreadVisits",
                columns: new[] { "ThreadId", "UserEmail" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ThreadVisits");

            migrationBuilder.DropIndex(
                name: "IX_ThreadSubscriptions_ThreadId_UserEmail",
                table: "ThreadSubscriptions");

            migrationBuilder.DropIndex(
                name: "IX_PostReports_PostId_ReporterEmail",
                table: "PostReports");

            migrationBuilder.DropIndex(
                name: "IX_PostReactions_PostId_UserEmail_Type",
                table: "PostReactions");

            migrationBuilder.DropIndex(
                name: "IX_ForumTags_Slug",
                table: "ForumTags");

            migrationBuilder.DropIndex(
                name: "IX_ForumCategories_Slug",
                table: "ForumCategories");

            migrationBuilder.UpdateData(
                table: "ForumCategories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 3, 7, 25, 484, DateTimeKind.Utc).AddTicks(3286));

            migrationBuilder.UpdateData(
                table: "ForumCategories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 3, 7, 25, 484, DateTimeKind.Utc).AddTicks(3292));

            migrationBuilder.UpdateData(
                table: "ForumCategories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 3, 7, 25, 484, DateTimeKind.Utc).AddTicks(3293));

            migrationBuilder.UpdateData(
                table: "ForumCategories",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 3, 7, 25, 484, DateTimeKind.Utc).AddTicks(3295));

            migrationBuilder.UpdateData(
                table: "ForumCategories",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 3, 7, 25, 484, DateTimeKind.Utc).AddTicks(3296));

            migrationBuilder.CreateIndex(
                name: "IX_ThreadSubscriptions_ThreadId",
                table: "ThreadSubscriptions",
                column: "ThreadId");

            migrationBuilder.CreateIndex(
                name: "IX_PostReports_PostId",
                table: "PostReports",
                column: "PostId");

            migrationBuilder.CreateIndex(
                name: "IX_PostReactions_PostId",
                table: "PostReactions",
                column: "PostId");
        }
    }
}
