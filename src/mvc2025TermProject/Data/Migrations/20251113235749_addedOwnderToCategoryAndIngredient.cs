using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mvc2025TermProject.Data.Migrations
{
    /// <inheritdoc />
    public partial class addedOwnderToCategoryAndIngredient : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OwnerId",
                table: "IngredientList",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OwnerId",
                table: "CategoryList",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_IngredientList_OwnerId",
                table: "IngredientList",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_CategoryList_OwnerId",
                table: "CategoryList",
                column: "OwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_CategoryList_AspNetUsers_OwnerId",
                table: "CategoryList",
                column: "OwnerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_IngredientList_AspNetUsers_OwnerId",
                table: "IngredientList",
                column: "OwnerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CategoryList_AspNetUsers_OwnerId",
                table: "CategoryList");

            migrationBuilder.DropForeignKey(
                name: "FK_IngredientList_AspNetUsers_OwnerId",
                table: "IngredientList");

            migrationBuilder.DropIndex(
                name: "IX_IngredientList_OwnerId",
                table: "IngredientList");

            migrationBuilder.DropIndex(
                name: "IX_CategoryList_OwnerId",
                table: "CategoryList");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "IngredientList");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "CategoryList");
        }
    }
}
