using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mvc2025TermProject.Data.Migrations
{
    /// <inheritdoc />
    public partial class addedRelationShipBetweenRecipeCategoryModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategoryID",
                table: "RecipeList",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RecipeList_CategoryID",
                table: "RecipeList",
                column: "CategoryID");

            migrationBuilder.AddForeignKey(
                name: "FK_Recipe_CategoryID",
                table: "RecipeList",
                column: "CategoryID",
                principalTable: "CategoryList",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Recipe_CategoryID",
                table: "RecipeList");

            migrationBuilder.DropIndex(
                name: "IX_RecipeList_CategoryID",
                table: "RecipeList");

            migrationBuilder.DropColumn(
                name: "CategoryID",
                table: "RecipeList");
        }
    }
}
