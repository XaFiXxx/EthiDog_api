namespace EthiDog.Api.Dtos.Reponses;

public class QuestionOptionDto
{
    public Guid Id { get; set; }
    public Guid QuestionnaireQuestionId { get; set; }

    public string Code { get; set; } = null!;
    public string Text { get; set; } = null!;
    public int DisplayOrder { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}