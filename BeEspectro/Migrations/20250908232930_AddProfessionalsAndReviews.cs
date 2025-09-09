using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BeEspectro.Migrations
{
    /// <inheritdoc />
    public partial class AddProfessionalsAndReviews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Telefone",
                table: "Doctors",
                newName: "Specialty");

            migrationBuilder.RenameColumn(
                name: "Nome",
                table: "Doctors",
                newName: "PhotoUrl");

            migrationBuilder.RenameColumn(
                name: "FotoUrl",
                table: "Doctors",
                newName: "Phone");

            migrationBuilder.RenameColumn(
                name: "Especialidade",
                table: "Doctors",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "Endereco",
                table: "Doctors",
                newName: "Education");

            migrationBuilder.RenameColumn(
                name: "DataCadastro",
                table: "Doctors",
                newName: "DateCreation");

            migrationBuilder.RenameColumn(
                name: "Cidade",
                table: "Doctors",
                newName: "City");

            migrationBuilder.RenameColumn(
                name: "AnosExperiencia",
                table: "Doctors",
                newName: "YearsExperience");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "Doctors",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Approach",
                table: "Doctors",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "ProfessionalReviews",
                columns: table => new
                {
                    ReviewId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProfessionalId = table.Column<int>(type: "INTEGER", nullable: false),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    Rating = table.Column<int>(type: "INTEGER", nullable: false),
                    Comment = table.Column<string>(type: "TEXT", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfessionalReviews", x => x.ReviewId);
                    table.ForeignKey(
                        name: "FK_ProfessionalReviews_Doctors_ProfessionalId",
                        column: x => x.ProfessionalId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProfessionalReviews_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProfessionalReviews_ProfessionalId",
                table: "ProfessionalReviews",
                column: "ProfessionalId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfessionalReviews_UserId",
                table: "ProfessionalReviews",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProfessionalReviews");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "Approach",
                table: "Doctors");

            migrationBuilder.RenameColumn(
                name: "YearsExperience",
                table: "Doctors",
                newName: "AnosExperiencia");

            migrationBuilder.RenameColumn(
                name: "Specialty",
                table: "Doctors",
                newName: "Telefone");

            migrationBuilder.RenameColumn(
                name: "PhotoUrl",
                table: "Doctors",
                newName: "Nome");

            migrationBuilder.RenameColumn(
                name: "Phone",
                table: "Doctors",
                newName: "FotoUrl");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Doctors",
                newName: "Especialidade");

            migrationBuilder.RenameColumn(
                name: "Education",
                table: "Doctors",
                newName: "Endereco");

            migrationBuilder.RenameColumn(
                name: "DateCreation",
                table: "Doctors",
                newName: "DataCadastro");

            migrationBuilder.RenameColumn(
                name: "City",
                table: "Doctors",
                newName: "Cidade");
        }
    }
}
