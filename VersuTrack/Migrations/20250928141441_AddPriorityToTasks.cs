using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VersuTrack.Migrations
{
    /// <inheritdoc />
    public partial class AddPriorityToTasks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tasks_Animals_AnimalId",
                table: "Tasks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Tasks",
                table: "Tasks");

            migrationBuilder.RenameTable(
                name: "Tasks",
                newName: "WorkTasks");

            migrationBuilder.RenameIndex(
                name: "IX_Tasks_AnimalId",
                table: "WorkTasks",
                newName: "IX_WorkTasks_AnimalId");

            migrationBuilder.AddColumn<string>(
                name: "Priority",
                table: "WorkTasks",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WorkTasks",
                table: "WorkTasks",
                column: "WorkTaskId");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkTasks_Animals_AnimalId",
                table: "WorkTasks",
                column: "AnimalId",
                principalTable: "Animals",
                principalColumn: "AnimalId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkTasks_Animals_AnimalId",
                table: "WorkTasks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WorkTasks",
                table: "WorkTasks");

            migrationBuilder.DropColumn(
                name: "Priority",
                table: "WorkTasks");

            migrationBuilder.RenameTable(
                name: "WorkTasks",
                newName: "Tasks");

            migrationBuilder.RenameIndex(
                name: "IX_WorkTasks_AnimalId",
                table: "Tasks",
                newName: "IX_Tasks_AnimalId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tasks",
                table: "Tasks",
                column: "WorkTaskId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_Animals_AnimalId",
                table: "Tasks",
                column: "AnimalId",
                principalTable: "Animals",
                principalColumn: "AnimalId");
        }
    }
}
