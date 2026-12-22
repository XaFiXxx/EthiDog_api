using System.ComponentModel.DataAnnotations;

namespace EthiDog.Api.Dtos.DogBreed;

public class UpdatePhysicalCharacteristicsDto : IValidatableObject
{
    [Range(typeof(decimal), "0", "999.99",
        MinimumIsExclusive = true,
        ParseLimitsInInvariantCulture = true)]
    public decimal? MaleHeightMinCm { get; set; }

    [Range(typeof(decimal), "0", "999.99",
        MinimumIsExclusive = true,
        ParseLimitsInInvariantCulture = true)]
    public decimal? MaleHeightMaxCm { get; set; }

    [Range(typeof(decimal), "0", "999.99",
        MinimumIsExclusive = true,
        ParseLimitsInInvariantCulture = true)]
    public decimal? FemaleHeightMinCm { get; set; }

    [Range(typeof(decimal), "0", "999.99",
        MinimumIsExclusive = true,
        ParseLimitsInInvariantCulture = true)]
    public decimal? FemaleHeightMaxCm { get; set; }

    [Range(typeof(decimal), "0", "999.99",
        MinimumIsExclusive = true,
        ParseLimitsInInvariantCulture = true)]
    public decimal? MaleWeightMinKg { get; set; }

    [Range(typeof(decimal), "0", "999.99",
        MinimumIsExclusive = true,
        ParseLimitsInInvariantCulture = true)]
    public decimal? MaleWeightMaxKg { get; set; }

    [Range(typeof(decimal), "0", "999.99",
        MinimumIsExclusive = true,
        ParseLimitsInInvariantCulture = true)]
    public decimal? FemaleWeightMinKg { get; set; }

    [Range(typeof(decimal), "0", "999.99",
        MinimumIsExclusive = true,
        ParseLimitsInInvariantCulture = true)]
    public decimal? FemaleWeightMaxKg { get; set; }

    [Range(1, int.MaxValue)]
    public int? LifeExpectancyMin { get; set; }

    [Range(1, int.MaxValue)]
    public int? LifeExpectancyMax { get; set; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (MaleHeightMinCm > MaleHeightMaxCm)
        {
            yield return new ValidationResult(
                "La taille minimale du mâle ne peut pas dépasser sa taille maximale.",
                new[] { nameof(MaleHeightMinCm), nameof(MaleHeightMaxCm) });
        }

        if (FemaleHeightMinCm > FemaleHeightMaxCm)
        {
            yield return new ValidationResult(
                "La taille minimale de la femelle ne peut pas dépasser sa taille maximale.",
                new[] { nameof(FemaleHeightMinCm), nameof(FemaleHeightMaxCm) });
        }

        if (MaleWeightMinKg > MaleWeightMaxKg)
        {
            yield return new ValidationResult(
                "Le poids minimal du mâle ne peut pas dépasser son poids maximal.",
                new[] { nameof(MaleWeightMinKg), nameof(MaleWeightMaxKg) });
        }

        if (FemaleWeightMinKg > FemaleWeightMaxKg)
        {
            yield return new ValidationResult(
                "Le poids minimal de la femelle ne peut pas dépasser son poids maximal.",
                new[] { nameof(FemaleWeightMinKg), nameof(FemaleWeightMaxKg) });
        }

        if (LifeExpectancyMin > LifeExpectancyMax)
        {
            yield return new ValidationResult(
                "L'espérance de vie minimale ne peut pas dépasser l'espérance de vie maximale.",
                new[] { nameof(LifeExpectancyMin), nameof(LifeExpectancyMax) });
        }
    }
}