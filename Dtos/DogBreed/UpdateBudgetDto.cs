using System.ComponentModel.DataAnnotations;

namespace EthiDog.Api.Dtos.DogBreed;

public class UpdateBudgetDto : IValidatableObject
{
    [Range(typeof(decimal), "0", "99999999.99",
        ParseLimitsInInvariantCulture = true)]
    public decimal? PurchasePriceMin { get; set; }

    [Range(typeof(decimal), "0", "99999999.99",
        ParseLimitsInInvariantCulture = true)]
    public decimal? PurchasePriceMax { get; set; }

    [Range(typeof(decimal), "0", "99999999.99",
        MinimumIsExclusive = true,
        ParseLimitsInInvariantCulture = true)]
    public decimal? MonthlyCostMin { get; set; }

    [Range(typeof(decimal), "0", "99999999.99",
        MinimumIsExclusive = true,
        ParseLimitsInInvariantCulture = true)]
    public decimal? MonthlyCostMax { get; set; }

    public string? BudgetAdvice { get; set; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (PurchasePriceMin > PurchasePriceMax)
        {
            yield return new ValidationResult(
                "Le prix d'acquisition minimal ne peut pas dépasser le prix maximal.",
                new[] { nameof(PurchasePriceMin), nameof(PurchasePriceMax) });
        }

        if (MonthlyCostMin > MonthlyCostMax)
        {
            yield return new ValidationResult(
                "Le coût mensuel minimal ne peut pas dépasser le coût maximal.",
                new[] { nameof(MonthlyCostMin), nameof(MonthlyCostMax) });
        }
    }
}