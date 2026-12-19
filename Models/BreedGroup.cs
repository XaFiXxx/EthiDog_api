using EthiDog.Api.Helpers;

namespace EthiDog.Api.Models;

public class BreedGroup
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string Slug { get; private set; } = null!;
    public int FciGroupNumber { get; private set; }
    public string? Description { get; private set; }

    // Relations EF Core
    public List<BreedSection> Sections { get; private set; } = [];
    
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    // Constructeur EF Core
    private BreedGroup() { }

    public BreedGroup(
        string name,
        int fciGroupNumber,
        string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Le nom du groupe est obligatoire.",
                nameof(name));

        if (fciGroupNumber is < 1 or > 10)
            throw new ArgumentOutOfRangeException(
                nameof(fciGroupNumber),
                "Le numéro de groupe FCI doit être compris entre 1 et 10.");

        Id = Guid.NewGuid();
        Name = name.Trim();
        Slug = SlugHelper.Generate(Name);
        FciGroupNumber = fciGroupNumber;
        Description = description?.Trim();
        CreatedAt = DateTimeOffset.UtcNow;
    }
    
    public void Update(
        string name,
        int fciGroupNumber,
        string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Le nom du groupe est obligatoire.",
                nameof(name));

        if (fciGroupNumber is < 1 or > 10)
            throw new ArgumentOutOfRangeException(
                nameof(fciGroupNumber),
                "Le numéro de groupe FCI doit être compris entre 1 et 10.");

        Name = name.Trim();
        Slug = SlugHelper.Generate(Name);
        FciGroupNumber = fciGroupNumber;
        Description = description?.Trim();
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}