using EthiDog.Api.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace EthiDog.Api.Dtos.Questions;

public class CreateQuestionDto
{
    [Required(ErrorMessage = "Le code de la question est obligatoire.")]
    [MaxLength(100)]
    public string Code { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Le contenu de la question est obligatoire.")]
    [MaxLength(300)]
    public string Text { get; set; } = string.Empty;
    
    [MaxLength(1000)]
    public string? Description { get; set; }
    
    [Range(1, int.MaxValue)]
    public int DisplayOrder { get; set; }
    
    [EnumDataType(typeof(QuestionType))]
    public QuestionType QuestionType { get; set; }
}