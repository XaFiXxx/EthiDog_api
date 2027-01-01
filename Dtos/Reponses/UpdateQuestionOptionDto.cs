using System.ComponentModel.DataAnnotations;

namespace EthiDog.Api.Dtos.Reponses;

public class UpdateQuestionOptionDto
{
    [Required(ErrorMessage = "Le texte de la réponse est obligatoire.")]
    [MaxLength(200)]
    public string Text { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int DisplayOrder { get; set; }
}