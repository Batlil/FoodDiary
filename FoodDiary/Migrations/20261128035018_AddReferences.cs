using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodDiary.Migrations
{
    /// <inheritdoc />
    public partial class AddReferences : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FoodPlaceId",
                table: "MealEntries",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MealCategoryId",
                table: "MealEntries",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "FoodPlaces",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FoodPlaces", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MealCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MealCategories", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MealEntries_FoodPlaceId",
                table: "MealEntries",
                column: "FoodPlaceId");

            migrationBuilder.CreateIndex(
                name: "IX_MealEntries_MealCategoryId",
                table: "MealEntries",
                column: "MealCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_MealEntries_FoodPlaces_FoodPlaceId",
                table: "MealEntries",
                column: "FoodPlaceId",
                principalTable: "FoodPlaces",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MealEntries_MealCategories_MealCategoryId",
                table: "MealEntries",
                column: "MealCategoryId",
                principalTable: "MealCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MealEntries_FoodPlaces_FoodPlaceId",
                table: "MealEntries");

            migrationBuilder.DropForeignKey(
                name: "FK_MealEntries_MealCategories_MealCategoryId",
                table: "MealEntries");

            migrationBuilder.DropTable(
                name: "FoodPlaces");

            migrationBuilder.DropTable(
                name: "MealCategories");

            migrationBuilder.DropIndex(
                name: "IX_MealEntries_FoodPlaceId",
                table: "MealEntries");

            migrationBuilder.DropIndex(
                name: "IX_MealEntries_MealCategoryId",
                table: "MealEntries");

            migrationBuilder.DropColumn(
                name: "FoodPlaceId",
                table: "MealEntries");

            migrationBuilder.DropColumn(
                name: "MealCategoryId",
                table: "MealEntries");
        }
    }
}
