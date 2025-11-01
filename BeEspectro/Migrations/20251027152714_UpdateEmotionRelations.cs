using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BeEspectro.Migrations
{
    /// <inheritdoc />
    public partial class UpdateEmotionRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmotionStory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    UserCreation = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmotionStory", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmotionScene",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    StoryId = table.Column<int>(type: "INTEGER", nullable: false),
                    SceneText = table.Column<string>(type: "TEXT", nullable: false),
                    SceneImage = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmotionScene", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmotionScene_EmotionStory_StoryId",
                        column: x => x.StoryId,
                        principalTable: "EmotionStory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmotionChoice",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SceneId = table.Column<int>(type: "INTEGER", nullable: false),
                    ChoiceText = table.Column<string>(type: "TEXT", nullable: false),
                    ChoiceImage = table.Column<string>(type: "TEXT", nullable: false),
                    ResultType = table.Column<string>(type: "TEXT", nullable: false),
                    NextSceneId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmotionChoice", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmotionChoice_EmotionScene_SceneId",
                        column: x => x.SceneId,
                        principalTable: "EmotionScene",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmotionChoice_SceneId",
                table: "EmotionChoice",
                column: "SceneId");

            migrationBuilder.CreateIndex(
                name: "IX_EmotionScene_StoryId",
                table: "EmotionScene",
                column: "StoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmotionChoice");

            migrationBuilder.DropTable(
                name: "EmotionScene");

            migrationBuilder.DropTable(
                name: "EmotionStory");
        }
    }
}
