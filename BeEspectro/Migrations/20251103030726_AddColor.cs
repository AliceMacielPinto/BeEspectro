using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BeEspectro.Migrations
{
    /// <inheritdoc />
    public partial class AddColor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApprovedAt",
                table: "HealthTreatments");

            migrationBuilder.DropColumn(
                name: "ApprovedBy",
                table: "HealthTreatments");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "HealthTreatments");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "HealthTreatments");

            migrationBuilder.DropColumn(
                name: "CreatedIp",
                table: "HealthTreatments");

            migrationBuilder.DropColumn(
                name: "Doctor",
                table: "HealthTreatments");

            migrationBuilder.DropColumn(
                name: "RejectionReason",
                table: "HealthTreatments");

            migrationBuilder.DropColumn(
                name: "ResponsibleDoctorEmail",
                table: "HealthTreatments");

            migrationBuilder.DropColumn(
                name: "ApprovedAt",
                table: "HealthTherapies");

            migrationBuilder.DropColumn(
                name: "ApprovedBy",
                table: "HealthTherapies");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "HealthTherapies");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "HealthTherapies");

            migrationBuilder.DropColumn(
                name: "CreatedIp",
                table: "HealthTherapies");

            migrationBuilder.DropColumn(
                name: "Doctor",
                table: "HealthTherapies");

            migrationBuilder.DropColumn(
                name: "RejectionReason",
                table: "HealthTherapies");

            migrationBuilder.DropColumn(
                name: "ResponsibleDoctorEmail",
                table: "HealthTherapies");

            migrationBuilder.AddColumn<string>(
                name: "Color",
                table: "Users",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Color",
                table: "Users");

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedAt",
                table: "HealthTreatments",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedBy",
                table: "HealthTreatments",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "HealthTreatments",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "HealthTreatments",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedIp",
                table: "HealthTreatments",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Doctor",
                table: "HealthTreatments",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RejectionReason",
                table: "HealthTreatments",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResponsibleDoctorEmail",
                table: "HealthTreatments",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedAt",
                table: "HealthTherapies",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedBy",
                table: "HealthTherapies",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "HealthTherapies",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "HealthTherapies",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedIp",
                table: "HealthTherapies",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Doctor",
                table: "HealthTherapies",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RejectionReason",
                table: "HealthTherapies",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResponsibleDoctorEmail",
                table: "HealthTherapies",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "ForumCategories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 1, 2, 29, 23, 183, DateTimeKind.Utc).AddTicks(7529));

            migrationBuilder.UpdateData(
                table: "ForumCategories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 1, 2, 29, 23, 183, DateTimeKind.Utc).AddTicks(7536));

            migrationBuilder.UpdateData(
                table: "ForumCategories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 1, 2, 29, 23, 183, DateTimeKind.Utc).AddTicks(7538));

            migrationBuilder.UpdateData(
                table: "ForumCategories",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 1, 2, 29, 23, 183, DateTimeKind.Utc).AddTicks(7540));

            migrationBuilder.UpdateData(
                table: "ForumCategories",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 1, 2, 29, 23, 183, DateTimeKind.Utc).AddTicks(7542));
        }
    }
}
