using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EthiDog.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddBusinessModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BreedGroups",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Slug = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    FciGroupNumber = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BreedGroups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QuestionnaireQuestions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Text = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    QuestionType = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionnaireQuestions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BreedSections",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Slug = table.Column<string>(type: "character varying(170)", maxLength: 170, nullable: false),
                    FciSectionNumber = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    BreedGroupId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BreedSections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BreedSections_BreedGroups_BreedGroupId",
                        column: x => x.BreedGroupId,
                        principalTable: "BreedGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QuestionnaireOptions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    QuestionnaireQuestionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Text = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionnaireOptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuestionnaireOptions_QuestionnaireQuestions_QuestionnaireQu~",
                        column: x => x.QuestionnaireQuestionId,
                        principalTable: "QuestionnaireQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DogBreeds",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Slug = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    OriginCountry = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Description = table.Column<string>(type: "text", nullable: false),
                    IsFciRecognized = table.Column<bool>(type: "boolean", nullable: false),
                    History = table.Column<string>(type: "text", nullable: true),
                    Temperament = table.Column<string>(type: "text", nullable: true),
                    CommonMisconceptions = table.Column<string>(type: "text", nullable: true),
                    ExerciseNeeds = table.Column<string>(type: "text", nullable: true),
                    MentalNeeds = table.Column<string>(type: "text", nullable: true),
                    EducationAdvice = table.Column<string>(type: "text", nullable: true),
                    SocializationAdvice = table.Column<string>(type: "text", nullable: true),
                    LivingConditions = table.Column<string>(type: "text", nullable: true),
                    ChildrenCompatibility = table.Column<string>(type: "text", nullable: true),
                    DogsCompatibility = table.Column<string>(type: "text", nullable: true),
                    OtherAnimalsCompatibility = table.Column<string>(type: "text", nullable: true),
                    HealthInformation = table.Column<string>(type: "text", nullable: true),
                    GroomingAdvice = table.Column<string>(type: "text", nullable: true),
                    IdealOwnerProfile = table.Column<string>(type: "text", nullable: true),
                    PointsOfVigilance = table.Column<string>(type: "text", nullable: true),
                    AdoptionAdvice = table.Column<string>(type: "text", nullable: true),
                    ReasonsToAdopt = table.Column<string>(type: "text", nullable: true),
                    ReasonsNotToAdopt = table.Column<string>(type: "text", nullable: true),
                    PhysicalAppearance = table.Column<string>(type: "text", nullable: true),
                    CoatType = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    CoatColors = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    MaleHeightMinCm = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    MaleHeightMaxCm = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    FemaleHeightMinCm = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    FemaleHeightMaxCm = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    MaleWeightMinKg = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    MaleWeightMaxKg = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    FemaleWeightMinKg = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    FemaleWeightMaxKg = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    LifeExpectancyMin = table.Column<int>(type: "integer", nullable: true),
                    LifeExpectancyMax = table.Column<int>(type: "integer", nullable: true),
                    PurchasePriceMin = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    PurchasePriceMax = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    MonthlyCostMin = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    MonthlyCostMax = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    BudgetAdvice = table.Column<string>(type: "text", nullable: true),
                    BreedSectionId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsPublished = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DogBreeds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DogBreeds_BreedSections_BreedSectionId",
                        column: x => x.BreedSectionId,
                        principalTable: "BreedSections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BreedCharacteristics",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DogBreedId = table.Column<Guid>(type: "uuid", nullable: false),
                    ActivityLevel = table.Column<int>(type: "integer", nullable: false),
                    MentalStimulationLevel = table.Column<int>(type: "integer", nullable: false),
                    GroomingLevel = table.Column<int>(type: "integer", nullable: false),
                    SheddingLevel = table.Column<int>(type: "integer", nullable: false),
                    VocalizationLevel = table.Column<int>(type: "integer", nullable: false),
                    PreyDriveLevel = table.Column<int>(type: "integer", nullable: false),
                    SolitudeSensitivityLevel = table.Column<int>(type: "integer", nullable: false),
                    TrainingComplexityLevel = table.Column<int>(type: "integer", nullable: false),
                    SizeCategory = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BreedCharacteristics", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BreedCharacteristics_DogBreeds_DogBreedId",
                        column: x => x.DogBreedId,
                        principalTable: "DogBreeds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BreedImages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DogBreedId = table.Column<Guid>(type: "uuid", nullable: false),
                    FilePath = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    AltText = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    IsPrimary = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BreedImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BreedImages_DogBreeds_DogBreedId",
                        column: x => x.DogBreedId,
                        principalTable: "DogBreeds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BreedCharacteristics_DogBreedId",
                table: "BreedCharacteristics",
                column: "DogBreedId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BreedGroups_FciGroupNumber",
                table: "BreedGroups",
                column: "FciGroupNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BreedGroups_Slug",
                table: "BreedGroups",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BreedImages_DogBreedId",
                table: "BreedImages",
                column: "DogBreedId",
                unique: true,
                filter: "\"IsPrimary\" = TRUE");

            migrationBuilder.CreateIndex(
                name: "IX_BreedImages_FilePath",
                table: "BreedImages",
                column: "FilePath",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BreedSections_BreedGroupId_FciSectionNumber",
                table: "BreedSections",
                columns: new[] { "BreedGroupId", "FciSectionNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BreedSections_BreedGroupId_Slug",
                table: "BreedSections",
                columns: new[] { "BreedGroupId", "Slug" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DogBreeds_BreedSectionId",
                table: "DogBreeds",
                column: "BreedSectionId");

            migrationBuilder.CreateIndex(
                name: "IX_DogBreeds_Slug",
                table: "DogBreeds",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QuestionnaireOptions_QuestionnaireQuestionId_Code",
                table: "QuestionnaireOptions",
                columns: new[] { "QuestionnaireQuestionId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QuestionnaireQuestions_Code",
                table: "QuestionnaireQuestions",
                column: "Code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BreedCharacteristics");

            migrationBuilder.DropTable(
                name: "BreedImages");

            migrationBuilder.DropTable(
                name: "QuestionnaireOptions");

            migrationBuilder.DropTable(
                name: "DogBreeds");

            migrationBuilder.DropTable(
                name: "QuestionnaireQuestions");

            migrationBuilder.DropTable(
                name: "BreedSections");

            migrationBuilder.DropTable(
                name: "BreedGroups");
        }
    }
}
