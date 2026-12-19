using System.ComponentModel.DataAnnotations;

namespace EthiDog.Api.Dtos.BreedGroup;

public class CreateBreedGroupDto
{
    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [MaxLength(100, ErrorMessage = "Le nom ne peut pas dépasser 100 caractères.")]
    public string Name { get; set; } = string.Empty;

    [Range(1, 10, ErrorMessage = "Le numéro FCI doit être compris entre 1 et 10.")]
    public int FciGroupNumber { get; set; }

    [MaxLength(1000, ErrorMessage = "La description ne peut pas dépasser 1000 caractères.")]
    public string? Description { get; set; }
}