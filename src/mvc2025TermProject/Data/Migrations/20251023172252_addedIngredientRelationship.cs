using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mvc2025TermProject.Data.Migrations
{
    /// <inheritdoc />
    public partial class addedIngredientRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Ingredient",
                table: "Recipes");

            migrationBuilder.AddColumn<int>(
                name: "IngredientID",
                table: "Recipes",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_IngredientID",
                table: "Recipes",
                column: "IngredientID");

            migrationBuilder.AddForeignKey(
                name: "FK_Recipes_Ingredients_IngredientID",
                table: "Recipes",
                column: "IngredientID",
                principalTable: "Ingredients",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Recipes_Ingredients_IngredientID",
                table: "Recipes");

            migrationBuilder.DropIndex(
                name: "IX_Recipes_IngredientID",
                table: "Recipes");

            migrationBuilder.DropColumn(
                name: "IngredientID",
                table: "Recipes");

            migrationBuilder.AddColumn<string>(
                name: "Ingredient",
                table: "Recipes",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
