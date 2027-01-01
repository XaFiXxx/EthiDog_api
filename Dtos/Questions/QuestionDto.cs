using EthiDog.Api.Models.Enums;
using EthiDog.Api.Dtos.Reponses;

namespace EthiDog.Api.Dtos.Questions;

public class QuestionDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = null!;
    public string Text { get; set; } = null!;
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public QuestionType QuestionType { get; set; }
    public List<QuestionOptionDto> Options { get; set; } = [];
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}   