namespace EthiDog.Api.Models;

public class BreedImage
{
    public Guid Id { get; private set; }
    public Guid DogBreedId { get; private set; }
    public DogBreed DogBreed { get; private set; } = null!;
    public string FilePath { get; private set; } = null!;
    public string AltText { get; private set; } = null!;
    public bool IsPrimary { get; private set; }

    private BreedImage() {}

    public BreedImage(
        Guid dogBreedId,
        string filePath,
        string altText)
    {
        if (dogBreedId == Guid.Empty)
            throw new ArgumentException(
                "L'identifiant de la race est obligatoire.",
                nameof(dogBreedId));

        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException(
                "Le chemin de l'image ne peut pas être vide.",
                nameof(filePath));

        if (string.IsNullOrWhiteSpace(altText))
            throw new ArgumentException(
                "La description de l'image ne peut pas être vide.",
                nameof(altText));

        Id = Guid.NewGuid();
        DogBreedId = dogBreedId;
        FilePath = filePath.Trim();
        AltText = altText.Trim();
        IsPrimary = false;
    }
    
    public void UpdateFilePath(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException(
                "Le chemin de l'image ne peut pas être vide.",
                nameof(filePath));

        FilePath = filePath.Trim();
    }

    public void UpdateAltText(string altText)
    {
        if (string.IsNullOrWhiteSpace(altText))
            throw new ArgumentException(
                "La description de l'image ne peut pas être vide.",
                nameof(altText));

        AltText = altText.Trim();
    }

    internal void SetPrimary()
    {
        IsPrimary = true;
    }

    internal void RemovePrimary()
    {
        IsPrimary = false;
    }
}