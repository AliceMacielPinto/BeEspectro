using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BeEspectro.Migrations
{
    /// <inheritdoc />
    public partial class AddEmotionsUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmotionSituation_Emotions_EmotionId",
                table: "EmotionSituation");

            migrationBuilder.DropForeignKey(
                name: "FK_EmotionToDo_Emotions_EmotionId",
                table: "EmotionToDo");

            migrationBuilder.DropIndex(
                name: "IX_EmotionToDo_EmotionId",
                table: "EmotionToDo");

            migrationBuilder.DropIndex(
                name: "IX_EmotionSituation_EmotionId",
                table: "EmotionSituation");

            migrationBuilder.AddColumn<int>(
                name: "EmotionsId",
                table: "EmotionToDo",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EmotionsId",
                table: "EmotionSituation",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmotionToDo_EmotionsId",
                table: "EmotionToDo",
                column: "EmotionsId");

            migrationBuilder.CreateIndex(
                name: "IX_EmotionSituation_EmotionsId",
                table: "EmotionSituation",
                column: "EmotionsId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmotionSituation_Emotions_EmotionsId",
                table: "EmotionSituation",
                column: "EmotionsId",
                principalTable: "Emotions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EmotionToDo_Emotions_EmotionsId",
                table: "EmotionToDo",
                column: "EmotionsId",
                principalTable: "Emotions",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmotionSituation_Emotions_EmotionsId",
                table: "EmotionSituation");

            migrationBuilder.DropForeignKey(
                name: "FK_EmotionToDo_Emotions_EmotionsId",
                table: "EmotionToDo");

            migrationBuilder.DropIndex(
                name: "IX_EmotionToDo_EmotionsId",
                table: "EmotionToDo");

            migrationBuilder.DropIndex(
                name: "IX_EmotionSituation_EmotionsId",
                table: "EmotionSituation");

            migrationBuilder.DropColumn(
                name: "EmotionsId",
                table: "EmotionToDo");

            migrationBuilder.DropColumn(
                name: "EmotionsId",
                table: "EmotionSituation");

            migrationBuilder.CreateIndex(
                name: "IX_EmotionToDo_EmotionId",
                table: "EmotionToDo",
                column: "EmotionId");

            migrationBuilder.CreateIndex(
                name: "IX_EmotionSituation_EmotionId",
                table: "EmotionSituation",
                column: "EmotionId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmotionSituation_Emotions_EmotionId",
                table: "EmotionSituation",
                column: "EmotionId",
                principalTable: "Emotions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EmotionToDo_Emotions_EmotionId",
                table: "EmotionToDo",
                column: "EmotionId",
                principalTable: "Emotions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
