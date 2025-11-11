using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mvc2025TermProject.Data.Migrations
{
    /// <inheritdoc />
    public partial class updatedCategoryModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CategoryName",
                table: "CategoryList");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "CategoryList");

            migrationBuilder.RenameColumn(
                name: "CategoryDescription",
                table: "CategoryList",
                newName: "PendingDescription");

            migrationBuilder.AddColumn<string>(
                name: "ApprovedCategoryName",
                table: "CategoryList",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedDescription",
                table: "CategoryList",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PendingCategoryName",
                table: "CategoryList",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "CategoryList",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApprovedCategoryName",
                table: "CategoryList");

            migrationBuilder.DropColumn(
                name: "ApprovedDescription",
                table: "CategoryList");

            migrationBuilder.DropColumn(
                name: "PendingCategoryName",
                table: "CategoryList");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "CategoryList");

            migrationBuilder.RenameColumn(
                name: "PendingDescription",
                table: "CategoryList",
                newName: "CategoryDescription");

            migrationBuilder.AddColumn<string>(
                name: "CategoryName",
                table: "CategoryList",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "CategoryList",
                type: "bit",
                nullable: true);
        }
    }
}
