namespace EthiDog.Api.Models;

public class QuestionnaireOption
{
    public Guid Id { get; private set; }
    public Guid QuestionnaireQuestionId { get; private set; }
    public QuestionnaireQuestion QuestionnaireQuestion { get; private set; } = null!;

    public string Code { get; private set; } = null!;
    public string Text { get; private set; } = null!;
    public int DisplayOrder { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    // Constructeur EF Core
    private QuestionnaireOption() { }

    // Constructeur métier
    public QuestionnaireOption(
        Guid questionnaireQuestionId,
        string code,
        string text,
        int displayOrder)
    {
        if (questionnaireQuestionId == Guid.Empty)
            throw new ArgumentException(
                "L'identifiant de la question est obligatoire.",
                nameof(questionnaireQuestionId));

        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException(
                "Le code ne peut pas être vide.",
                nameof(code));

        ValidateOption(text, displayOrder);

        Id = Guid.NewGuid();
        QuestionnaireQuestionId = questionnaireQuestionId;

        Code = code.Trim();
        Text = text.Trim();
        DisplayOrder = displayOrder;

        CreatedAt = DateTimeOffset.UtcNow;
    }

    // Modification
    public void Update(
        string text,
        int displayOrder)
    {
        ValidateOption(text, displayOrder);

        Text = text.Trim();
        DisplayOrder = displayOrder;

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Validation
    private static void ValidateOption(
        string text,
        int displayOrder)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException(
                "Le texte de la réponse ne peut pas être vide.",
                nameof(text));

        if (displayOrder <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(displayOrder),
                "L'ordre d'affichage doit être supérieur à 0.");
    }
}