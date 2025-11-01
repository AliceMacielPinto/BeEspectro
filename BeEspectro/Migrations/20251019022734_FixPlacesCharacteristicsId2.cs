using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BeEspectro.Migrations
{
    /// <inheritdoc />
    public partial class FixPlacesCharacteristicsId2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PlacesCharacteristics_Places_PlacesId",
                table: "PlacesCharacteristics");

            migrationBuilder.DropIndex(
                name: "IX_PlacesCharacteristics_PlacesId",
                table: "PlacesCharacteristics");

            migrationBuilder.DropColumn(
                name: "PlacesId",
                table: "PlacesCharacteristics");

            migrationBuilder.AddColumn<string>(
                name: "PlacesCharacteristics",
                table: "Places",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PlacesCharacteristics",
                table: "Places");

            migrationBuilder.AddColumn<int>(
                name: "PlacesId",
                table: "PlacesCharacteristics",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PlacesCharacteristics_PlacesId",
                table: "PlacesCharacteristics",
                column: "PlacesId");

            migrationBuilder.AddForeignKey(
                name: "FK_PlacesCharacteristics_Places_PlacesId",
                table: "PlacesCharacteristics",
                column: "PlacesId",
                principalTable: "Places",
                principalColumn: "Id");
        }
    }
}
