using EthiDog.Api.Models;
using EthiDog.Api.Dtos.BreedImage;
using EthiDog.Api.Dtos.BreedCharacteristic;

namespace EthiDog.Api.Dtos.DogBreed;

public class DogBreedDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? OriginCountry { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsFciRecognized { get; set; }

    // Histoire et comportement
    public string? History { get; set; }
    public string? Temperament { get; set; }
    public string? CommonMisconceptions { get; set; }

    // Besoins et éducation
    public string? ExerciseNeeds { get; set; }
    public string? MentalNeeds { get; set; }
    public string? EducationAdvice { get; set; }
    public string? SocializationAdvice { get; set; }

    // Conditions de vie et cohabitation
    public string? LivingConditions { get; set; }
    public string? ChildrenCompatibility { get; set; }
    public string? DogsCompatibility { get; set; }
    public string? OtherAnimalsCompatibility { get; set; }

    // Santé et entretien
    public string? HealthInformation { get; set; }
    public string? GroomingAdvice { get; set; }

    // Prévention et adoption responsable
    public string? IdealOwnerProfile { get; set; }
    public string? PointsOfVigilance { get; set; }
    public string? AdoptionAdvice { get; set; }
    public string? ReasonsToAdopt { get; set; }
    public string? ReasonsNotToAdopt { get; set; }

    // Apparence physique
    public string? PhysicalAppearance { get; set; }
    public string? CoatType { get; set; }
    public string? CoatColors { get; set; }

    // Taille des mâles
    public decimal? MaleHeightMinCm { get; set; }
    public decimal? MaleHeightMaxCm { get; set; }

    // Taille des femelles
    public decimal? FemaleHeightMinCm { get; set; }
    public decimal? FemaleHeightMaxCm { get; set; }

    // Poids des mâles
    public decimal? MaleWeightMinKg { get; set; }
    public decimal? MaleWeightMaxKg { get; set; }

    // Poids des femelles
    public decimal? FemaleWeightMinKg { get; set; }
    public decimal? FemaleWeightMaxKg { get; set; }

    // Espérance de vie
    public int? LifeExpectancyMin { get; set; }
    public int? LifeExpectancyMax { get; set; }

    // Budget indicatif en euros
    public decimal? PurchasePriceMin { get; set; }
    public decimal? PurchasePriceMax { get; set; }
    public decimal? MonthlyCostMin { get; set; }
    public decimal? MonthlyCostMax { get; set; }
    public string? BudgetAdvice { get; set; }
    
    public Guid? BreedSectionId { get; set; }
    
    public BreedCharacteristicDto? Characteristics { get; set; }

    public List<BreedImageDto> Images { get; set; } = [];
    
    public bool IsPublished { get; set; }
    
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}