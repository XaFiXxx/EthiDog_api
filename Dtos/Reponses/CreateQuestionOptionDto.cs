using System.ComponentModel.DataAnnotations;

namespace EthiDog.Api.Dtos.Reponses;

public class CreateQuestionOptionDto
{
    public Guid QuestionnaireQuestionId { get; set; }

    [Required(ErrorMessage = "Le code de la réponse est obligatoire.")]
    [MaxLength(100)]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le texte de la réponse est obligatoire.")]
    [MaxLength(200)]
    public string Text { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int DisplayOrder { get; set; }
}