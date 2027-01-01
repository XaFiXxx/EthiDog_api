using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EthiDog.Api.Migrations
{
    /// <inheritdoc />
    public partial class UniqueQuestionOptionDisplayOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_QuestionnaireOptions_QuestionnaireQuestionId_DisplayOrder",
                table: "QuestionnaireOptions",
                columns: new[] { "QuestionnaireQuestionId", "DisplayOrder" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_QuestionnaireOptions_QuestionnaireQuestionId_DisplayOrder",
                table: "QuestionnaireOptions");
        }
    }
}
