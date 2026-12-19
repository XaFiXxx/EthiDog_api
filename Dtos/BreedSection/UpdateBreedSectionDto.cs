using System.ComponentModel.DataAnnotations;
namespace EthiDog.Api.Dtos.BreedSection;

public class UpdateBreedSectionDto
{
    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [MaxLength(150, ErrorMessage = "Le nom ne peut pas dépasser 150 caractères.")]
    public string Name { get; set; } = string.Empty;
    
    [Range(1, int.MaxValue, ErrorMessage = "Le numéro de section FCI doit être supérieur à 0.")]
    public int FciSectionNumber { get; set; }
    
    [MaxLength(1000, ErrorMessage = "La description ne peut pas dépasser 1000 caractères.")]
    public string? Description { get; set; }
    
    public Guid BreedGroupId { get; set; }
}