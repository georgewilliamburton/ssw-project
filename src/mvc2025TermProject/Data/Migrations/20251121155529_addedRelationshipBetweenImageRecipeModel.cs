using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mvc2025TermProject.Data.Migrations
{
    /// <inheritdoc />
    public partial class addedRelationshipBetweenImageRecipeModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RecipeID",
                table: "ImagesList",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ImagesList_RecipeID",
                table: "ImagesList",
                column: "RecipeID");

            migrationBuilder.AddForeignKey(
                name: "FK_RecipeImage_RecipeID",
                table: "ImagesList",
                column: "RecipeID",
                principalTable: "RecipeList",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RecipeImage_RecipeID",
                table: "ImagesList");

            migrationBuilder.DropIndex(
                name: "IX_ImagesList_RecipeID",
                table: "ImagesList");

            migrationBuilder.DropColumn(
                name: "RecipeID",
                table: "ImagesList");
        }
    }
}
