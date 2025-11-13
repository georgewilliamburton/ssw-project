using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mvc2025TermProject.Data.Migrations
{
    /// <inheritdoc />
    public partial class updatedIngredientModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IngredientName",
                table: "IngredientList");

            migrationBuilder.DropColumn(
                name: "IngredientType",
                table: "IngredientList");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "IngredientList");

            migrationBuilder.AddColumn<string>(
                name: "ApprovedIngredientName",
                table: "IngredientList",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedIngredientType",
                table: "IngredientList",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PendingIngredientName",
                table: "IngredientList",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PendingIngredientType",
                table: "IngredientList",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "IngredientList",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApprovedIngredientName",
                table: "IngredientList");

            migrationBuilder.DropColumn(
                name: "ApprovedIngredientType",
                table: "IngredientList");

            migrationBuilder.DropColumn(
                name: "PendingIngredientName",
                table: "IngredientList");

            migrationBuilder.DropColumn(
                name: "PendingIngredientType",
                table: "IngredientList");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "IngredientList");

            migrationBuilder.AddColumn<string>(
                name: "IngredientName",
                table: "IngredientList",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "IngredientType",
                table: "IngredientList",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "IngredientList",
                type: "bit",
                nullable: true);
        }
    }
}
