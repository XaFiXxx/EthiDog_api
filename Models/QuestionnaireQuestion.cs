using EthiDog.Api.Models.Enums;

namespace EthiDog.Api.Models;

public class QuestionnaireQuestion
{
    public Guid Id { get; private set; }
    public string Code { get; private set; } = null!;
    public string Text { get; private set; } = null!;
    public string? Description { get; private set; }
    public int DisplayOrder { get; private set; }
    public bool IsActive { get; private set; }
    public QuestionType QuestionType { get; private set; }
    public List<QuestionnaireOption> Options { get; private set; } = [];

    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    // Constructeur EF Core
    private QuestionnaireQuestion() { }

    // Constructeur métier
    public QuestionnaireQuestion(
        string code,
        string text,
        string? description,
        int displayOrder,
        QuestionType questionType)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException(
                "Le code ne peut pas être vide.",
                nameof(code));

        ValidateQuestion(text, displayOrder, questionType);

        Id = Guid.NewGuid();

        Code = code.Trim();
        Text = text.Trim();
        Description = description?.Trim();
        DisplayOrder = displayOrder;
        QuestionType = questionType;

        IsActive = false;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    // Modification
    public void Update(
        string text,
        string? description,
        int displayOrder,
        QuestionType questionType)
    {
        ValidateQuestion(text, displayOrder, questionType);

        Text = text.Trim();
        Description = description?.Trim();
        DisplayOrder = displayOrder;
        QuestionType = questionType;

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Activation
    public void Activate()
    {
        if (Options.Count < 2)
            throw new InvalidOperationException(
                "Impossible d'activer une question avec moins de deux réponses.");

        IsActive = true;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Validation
    private static void ValidateQuestion(
        string text,
        int displayOrder,
        QuestionType questionType)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException(
                "Le texte ne peut pas être vide.",
                nameof(text));

        if (displayOrder <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(displayOrder),
                "L'ordre d'affichage doit être supérieur à 0.");

        if (!Enum.IsDefined(questionType))
            throw new ArgumentOutOfRangeException(
                nameof(questionType),
                "Le type de question n'est pas valide.");
    }
}