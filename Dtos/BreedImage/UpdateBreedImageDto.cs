using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace EthiDog.Api.Dtos.BreedImage;

public class UpdateBreedImageDto
{
    public IFormFile? File { get; set; }

    [Required(ErrorMessage = "Le texte alternatif est obligatoire.")]
    [MaxLength(300)]
    public string AltText { get; set; } = string.Empty;
}