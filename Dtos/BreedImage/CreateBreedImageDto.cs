using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace EthiDog.Api.Dtos.BreedImage;

public class CreateBreedImageDto
{
    public Guid DogBreedId { get; set; }

    [Required(ErrorMessage = "Une image est obligatoire.")]
    public IFormFile File { get; set; } = null!;

    [Required(ErrorMessage = "Le texte alternatif est obligatoire.")]
    [MaxLength(300)]
    public string AltText { get; set; } = string.Empty;
}