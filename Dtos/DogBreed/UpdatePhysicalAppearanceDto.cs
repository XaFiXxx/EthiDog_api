using System.ComponentModel.DataAnnotations;

namespace EthiDog.Api.Dtos.DogBreed;

public class UpdatePhysicalAppearanceDto
{
    public string? PhysicalAppearance { get; set; }

    [MaxLength(200)]
    public string? CoatType { get; set; }

    [MaxLength(300)]
    public string? CoatColors { get; set; }
}