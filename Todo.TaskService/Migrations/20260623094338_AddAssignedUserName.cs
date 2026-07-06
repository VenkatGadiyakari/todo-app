using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Todo.TaskService.Migrations
{
    /// <inheritdoc />
    public partial class AddAssignedUserName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AssignedUserName",
                table: "Tasks",
                type: "varchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssignedUserName",
                table: "Tasks");
        }
    }
}
