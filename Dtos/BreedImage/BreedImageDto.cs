namespace EthiDog.Api.Dtos.BreedImage;

public class BreedImageDto
{
    public Guid Id { get; set; }
    public Guid DogBreedId { get; set; }
    public string FilePath { get; set; } = string.Empty;
    public string AltText { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
}