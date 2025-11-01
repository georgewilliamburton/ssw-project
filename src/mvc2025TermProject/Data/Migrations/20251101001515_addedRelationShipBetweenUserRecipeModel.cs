using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mvc2025TermProject.Data.Migrations
{
    /// <inheritdoc />
    public partial class addedRelationShipBetweenUserRecipeModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OwnerId",
                table: "RecipeList",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RecipeList_OwnerId",
                table: "RecipeList",
                column: "OwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_RecipeList_AspNetUsers_OwnerId",
                table: "RecipeList",
                column: "OwnerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RecipeList_AspNetUsers_OwnerId",
                table: "RecipeList");

            migrationBuilder.DropIndex(
                name: "IX_RecipeList_OwnerId",
                table: "RecipeList");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "RecipeList");
        }
    }
}
