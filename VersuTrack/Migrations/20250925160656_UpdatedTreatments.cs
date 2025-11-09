using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VersuTrack.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedTreatments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TaskId",
                table: "Tasks",
                newName: "WorkTaskId");

            migrationBuilder.AddColumn<string>(
                name: "Diagnosis",
                table: "Treatments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DoctorId",
                table: "Treatments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FinalExamination",
                table: "Treatments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Symptoms",
                table: "Treatments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TreatmentSchedules",
                columns: table => new
                {
                    TreatmentScheduleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Morning = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Noon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Evening = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    TreatmentId = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TreatmentSchedules", x => x.TreatmentScheduleId);
                    table.ForeignKey(
                        name: "FK_TreatmentSchedules_Treatments_TreatmentId",
                        column: x => x.TreatmentId,
                        principalTable: "Treatments",
                        principalColumn: "TreatmentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Treatments_DoctorId",
                table: "Treatments",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_TreatmentSchedules_TreatmentId",
                table: "TreatmentSchedules",
                column: "TreatmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Treatments_Users_DoctorId",
                table: "Treatments",
                column: "DoctorId",
                principalTable: "Users",
                principalColumn: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Treatments_Users_DoctorId",
                table: "Treatments");

            migrationBuilder.DropTable(
                name: "TreatmentSchedules");

            migrationBuilder.DropIndex(
                name: "IX_Treatments_DoctorId",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Diagnosis",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "DoctorId",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "FinalExamination",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Symptoms",
                table: "Treatments");

            migrationBuilder.RenameColumn(
                name: "WorkTaskId",
                table: "Tasks",
                newName: "TaskId");
        }
    }
}
