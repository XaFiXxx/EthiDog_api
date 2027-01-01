using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EthiDog.Api.Migrations
{
    /// <inheritdoc />
    public partial class UniqueQuestionDisplayOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_QuestionnaireQuestions_DisplayOrder",
                table: "QuestionnaireQuestions",
                column: "DisplayOrder",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_QuestionnaireQuestions_DisplayOrder",
                table: "QuestionnaireQuestions");
        }
    }
}
