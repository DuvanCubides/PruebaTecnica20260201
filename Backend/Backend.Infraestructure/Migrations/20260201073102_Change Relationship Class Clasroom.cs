using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class ChangeRelationshipClassClasroom : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Classrooms_Subjects_SubjectId",
                table: "Classrooms");

            migrationBuilder.RenameColumn(
                name: "SubjectId",
                table: "Classrooms",
                newName: "ClassId");

            migrationBuilder.RenameIndex(
                name: "IX_Classrooms_SubjectId",
                table: "Classrooms",
                newName: "IX_Classrooms_ClassId");

            migrationBuilder.AddForeignKey(
                name: "FK_Classrooms_Classes_ClassId",
                table: "Classrooms",
                column: "ClassId",
                principalTable: "Classes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Classrooms_Classes_ClassId",
                table: "Classrooms");

            migrationBuilder.RenameColumn(
                name: "ClassId",
                table: "Classrooms",
                newName: "SubjectId");

            migrationBuilder.RenameIndex(
                name: "IX_Classrooms_ClassId",
                table: "Classrooms",
                newName: "IX_Classrooms_SubjectId");

            migrationBuilder.AddForeignKey(
                name: "FK_Classrooms_Subjects_SubjectId",
                table: "Classrooms",
                column: "SubjectId",
                principalTable: "Subjects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
