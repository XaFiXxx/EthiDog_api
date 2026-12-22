using System.ComponentModel.DataAnnotations;

namespace EthiDog.Api.Dtos.DogBreed;

public class CreateDogBreedDto
{
    [Required(ErrorMessage = "Le nom de la race est obligatoire.")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "La description de la race est obligatoire.")]
    public string Description { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? OriginCountry { get; set; }

    public bool IsFciRecognized { get; set; }

    public Guid? BreedSectionId { get; set; }
}