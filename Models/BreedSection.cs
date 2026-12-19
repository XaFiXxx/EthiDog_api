using EthiDog.Api.Helpers;

namespace EthiDog.Api.Models;

public class BreedSection
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string Slug { get; private set; } = null!;
    public int FciSectionNumber { get; private set; }
    public string? Description { get; private set; }

    // Relations EF Core
    public Guid BreedGroupId { get; private set; }
    public BreedGroup BreedGroup { get; private set; } = null!;
    public List<DogBreed> DogBreeds { get; private set; } = [];
    
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    // Constructeur EF Core
    private BreedSection() { }

    public BreedSection(
        string name,
        int fciSectionNumber,
        Guid breedGroupId,
        string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Le nom de la section est obligatoire.",
                nameof(name));

        if (fciSectionNumber <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(fciSectionNumber),
                "Le numéro de section doit être supérieur à 0.");

        if (breedGroupId == Guid.Empty)
            throw new ArgumentException(
                "Le groupe de la section est obligatoire.",
                nameof(breedGroupId));

        Id = Guid.NewGuid();
        Name = name.Trim();
        Slug = SlugHelper.Generate(Name);
        FciSectionNumber = fciSectionNumber;
        Description = description?.Trim();
        BreedGroupId = breedGroupId;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public void Update(
        string name,
        int fciSectionNumber,
        Guid breedGroupId,
        string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Le nom de la section est obligatoire.",
                nameof(name));

        if (fciSectionNumber <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(fciSectionNumber),
                "Le numéro de section doit être supérieur à 0.");

        if (breedGroupId == Guid.Empty)
            throw new ArgumentException(
                "Le groupe de la section est obligatoire.",
                nameof(breedGroupId));
        
        Name = name.Trim();
        Slug = SlugHelper.Generate(Name);
        FciSectionNumber = fciSectionNumber;
        Description = description?.Trim();
        BreedGroupId = breedGroupId;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}