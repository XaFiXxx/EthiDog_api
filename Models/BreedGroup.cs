using PawRespect.Api.Helpers;

namespace PawRespect.Api.Models;

public class BreedGroup
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string Slug { get; private set; } = null!;
    public int FciGroupNumber { get; private set; }
    public string? Description { get; private set; }

    // Relations EF Core
    public List<BreedSection> Sections { get; private set; } = [];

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
    }
}