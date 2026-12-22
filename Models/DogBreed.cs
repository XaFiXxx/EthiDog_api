using EthiDog.Api.Helpers;
using EthiDog.Api.Models.Enums;

namespace EthiDog.Api.Models;

public class DogBreed
{
    // Identité de la race
    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string Slug { get; private set; } = null!;
    public string? OriginCountry { get; private set; }
    public string Description { get; private set; } = null!;
    public bool IsFciRecognized { get; private set; }

    // Histoire et comportement
    public string? History { get; private set; }
    public string? Temperament { get; private set; }
    public string? CommonMisconceptions { get; private set; }

    // Besoins et éducation
    public string? ExerciseNeeds { get; private set; }
    public string? MentalNeeds { get; private set; }
    public string? EducationAdvice { get; private set; }
    public string? SocializationAdvice { get; private set; }

    // Conditions de vie et cohabitation
    public string? LivingConditions { get; private set; }
    public string? ChildrenCompatibility { get; private set; }
    public string? DogsCompatibility { get; private set; }
    public string? OtherAnimalsCompatibility { get; private set; }

    // Santé et entretien
    public string? HealthInformation { get; private set; }
    public string? GroomingAdvice { get; private set; }

    // Prévention et adoption responsable
    public string? IdealOwnerProfile { get; private set; }
    public string? PointsOfVigilance { get; private set; }
    public string? AdoptionAdvice { get; private set; }
    public string? ReasonsToAdopt { get; private set; }
    public string? ReasonsNotToAdopt { get; private set; }

    // Apparence physique
    public string? PhysicalAppearance { get; private set; }
    public string? CoatType { get; private set; }
    public string? CoatColors { get; private set; }

    // Taille des mâles
    public decimal? MaleHeightMinCm { get; private set; }
    public decimal? MaleHeightMaxCm { get; private set; }

    // Taille des femelles
    public decimal? FemaleHeightMinCm { get; private set; }
    public decimal? FemaleHeightMaxCm { get; private set; }

    // Poids des mâles
    public decimal? MaleWeightMinKg { get; private set; }
    public decimal? MaleWeightMaxKg { get; private set; }

    // Poids des femelles
    public decimal? FemaleWeightMinKg { get; private set; }
    public decimal? FemaleWeightMaxKg { get; private set; }

    // Espérance de vie
    public int? LifeExpectancyMin { get; private set; }
    public int? LifeExpectancyMax { get; private set; }

    // Budget indicatif en euros
    public decimal? PurchasePriceMin { get; private set; }
    public decimal? PurchasePriceMax { get; private set; }
    public decimal? MonthlyCostMin { get; private set; }
    public decimal? MonthlyCostMax { get; private set; }
    public string? BudgetAdvice { get; private set; }

    // Relations EF Core
    public Guid? BreedSectionId { get; private set; }
    public BreedSection? BreedSection { get; private set; }

    public BreedCharacteristic? Characteristics { get; private set; }
    public List<BreedImage> Images { get; private set; } = [];

    // Publication et suivi
    public bool IsPublished { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    // Constructeur EF Core
    private DogBreed() { }

    // Constructeur métier
    public DogBreed(
        string name,
        string description,
        bool isFciRecognized,
        Guid? breedSectionId,
        string? originCountry = null)
    {
        ValidateGeneralInformation(name, description, isFciRecognized, breedSectionId);

        Id = Guid.NewGuid();

        Name = name.Trim();
        Slug = SlugHelper.Generate(Name);
        Description = description.Trim();
        OriginCountry = originCountry?.Trim();

        IsFciRecognized = isFciRecognized;
        BreedSectionId = breedSectionId;

        IsPublished = false;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    // Modification des informations générales
    public void UpdateGeneralInformation(
        string name,
        string description,
        string? originCountry,
        bool isFciRecognized,
        Guid? breedSectionId)
    {
        ValidateGeneralInformation(name, description, isFciRecognized, breedSectionId);

        Name = name.Trim();
        Slug = SlugHelper.Generate(Name);
        Description = description.Trim();
        OriginCountry = originCountry?.Trim();

        IsFciRecognized = isFciRecognized;

        if (BreedSectionId != breedSectionId)
            BreedSection = null;

        BreedSectionId = breedSectionId;

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Histoire et comportement
    public void UpdateBehavior(
        string? history,
        string? temperament,
        string? commonMisconceptions)
    {
        History = history?.Trim();
        Temperament = temperament?.Trim();
        CommonMisconceptions = commonMisconceptions?.Trim();

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Besoins et éducation
    public void UpdateNeedsAndEducation(
        string? exerciseNeeds,
        string? mentalNeeds,
        string? educationAdvice,
        string? socializationAdvice)
    {
        ExerciseNeeds = exerciseNeeds?.Trim();
        MentalNeeds = mentalNeeds?.Trim();
        EducationAdvice = educationAdvice?.Trim();
        SocializationAdvice = socializationAdvice?.Trim();

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Conditions de vie et cohabitation
    public void UpdateLivingConditions(
        string? livingConditions,
        string? childrenCompatibility,
        string? dogsCompatibility,
        string? otherAnimalsCompatibility)
    {
        LivingConditions = livingConditions?.Trim();
        ChildrenCompatibility = childrenCompatibility?.Trim();
        DogsCompatibility = dogsCompatibility?.Trim();
        OtherAnimalsCompatibility = otherAnimalsCompatibility?.Trim();

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Santé et entretien
    public void UpdateHealthAndGrooming(
        string? healthInformation,
        string? groomingAdvice)
    {
        HealthInformation = healthInformation?.Trim();
        GroomingAdvice = groomingAdvice?.Trim();

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Prévention et adoption responsable
    public void UpdateAdoptionInformation(
        string? idealOwnerProfile,
        string? pointsOfVigilance,
        string? adoptionAdvice,
        string? reasonsToAdopt,
        string? reasonsNotToAdopt)
    {
        IdealOwnerProfile = idealOwnerProfile?.Trim();
        PointsOfVigilance = pointsOfVigilance?.Trim();
        AdoptionAdvice = adoptionAdvice?.Trim();
        ReasonsToAdopt = reasonsToAdopt?.Trim();
        ReasonsNotToAdopt = reasonsNotToAdopt?.Trim();

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Apparence physique
    public void UpdatePhysicalAppearance(
        string? physicalAppearance,
        string? coatType,
        string? coatColors)
    {
        PhysicalAppearance = physicalAppearance?.Trim();
        CoatType = coatType?.Trim();
        CoatColors = coatColors?.Trim();

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Caractéristiques physiques
    public void UpdatePhysicalCharacteristics(
        decimal? maleHeightMinCm,
        decimal? maleHeightMaxCm,
        decimal? femaleHeightMinCm,
        decimal? femaleHeightMaxCm,
        decimal? maleWeightMinKg,
        decimal? maleWeightMaxKg,
        decimal? femaleWeightMinKg,
        decimal? femaleWeightMaxKg,
        int? lifeExpectancyMin,
        int? lifeExpectancyMax)
    {
        ValidateRange(
            maleHeightMinCm, maleHeightMaxCm,
            nameof(maleHeightMinCm), nameof(maleHeightMaxCm));

        ValidateRange(
            femaleHeightMinCm, femaleHeightMaxCm,
            nameof(femaleHeightMinCm), nameof(femaleHeightMaxCm));

        ValidateRange(
            maleWeightMinKg, maleWeightMaxKg,
            nameof(maleWeightMinKg), nameof(maleWeightMaxKg));

        ValidateRange(
            femaleWeightMinKg, femaleWeightMaxKg,
            nameof(femaleWeightMinKg), nameof(femaleWeightMaxKg));

        ValidateRange(
            lifeExpectancyMin, lifeExpectancyMax,
            nameof(lifeExpectancyMin), nameof(lifeExpectancyMax));

        MaleHeightMinCm = maleHeightMinCm;
        MaleHeightMaxCm = maleHeightMaxCm;

        FemaleHeightMinCm = femaleHeightMinCm;
        FemaleHeightMaxCm = femaleHeightMaxCm;

        MaleWeightMinKg = maleWeightMinKg;
        MaleWeightMaxKg = maleWeightMaxKg;

        FemaleWeightMinKg = femaleWeightMinKg;
        FemaleWeightMaxKg = femaleWeightMaxKg;

        LifeExpectancyMin = lifeExpectancyMin;
        LifeExpectancyMax = lifeExpectancyMax;

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Budget
    public void UpdateBudget(
        decimal? purchasePriceMin,
        decimal? purchasePriceMax,
        decimal? monthlyCostMin,
        decimal? monthlyCostMax,
        string? budgetAdvice)
    {
        ValidateRange(
            purchasePriceMin, purchasePriceMax,
            nameof(purchasePriceMin), nameof(purchasePriceMax),
            allowZero: true);

        ValidateRange(
            monthlyCostMin, monthlyCostMax,
            nameof(monthlyCostMin), nameof(monthlyCostMax));

        PurchasePriceMin = purchasePriceMin;
        PurchasePriceMax = purchasePriceMax;

        MonthlyCostMin = monthlyCostMin;
        MonthlyCostMax = monthlyCostMax;

        BudgetAdvice = budgetAdvice?.Trim();

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Image principale
    public void SetPrimaryImage(Guid imageId)
    {
        bool exists = Images.Any(image => image.Id == imageId);

        if (!exists)
        {
            throw new ArgumentException(
                "Cette image n'existe pas pour la race.",
                nameof(imageId));
        }

        foreach (var image in Images)
        {
            if (imageId == image.Id)
            {
                image.SetPrimary();
            }
            else
            {
                image.RemovePrimary();
            }
        }

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Publication
    public void Publish()
    {
        if (!Images.Any(image => image.IsPrimary))
        {
            throw new InvalidOperationException(
                "Impossible de publier une race sans une image principale.");
        }

        if (Characteristics is null)
        {
            throw new InvalidOperationException(
                "Impossible de publier une race sans caractéristiques.");
        }

        IsPublished = true;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Unpublish()
    {
        IsPublished = false;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
    
    public void SetCharacteristics(
        int activityLevel,
        int mentalStimulationLevel,
        int groomingLevel,
        int sheddingLevel,
        int vocalizationLevel,
        int preyDriveLevel,
        int solitudeSensitivityLevel,
        int trainingComplexityLevel,
        SizeCategory sizeCategory
    )
    {
        if (Characteristics is null)
        {
            Characteristics = new BreedCharacteristic(
                Id,
                activityLevel, 
                mentalStimulationLevel,
                groomingLevel,
                sheddingLevel,
                vocalizationLevel,
                preyDriveLevel,
                solitudeSensitivityLevel,
                trainingComplexityLevel,
                sizeCategory
            );
        }
        else
        {
            Characteristics.Update(
                activityLevel, 
                mentalStimulationLevel,
                groomingLevel,
                sheddingLevel,
                vocalizationLevel,
                preyDriveLevel,
                solitudeSensitivityLevel,
                trainingComplexityLevel,
                sizeCategory
            );
        }

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Validation des informations générales
    private static void ValidateGeneralInformation(
        string name,
        string description,
        bool isFciRecognized,
        Guid? breedSectionId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Le nom de la race est obligatoire.",
                nameof(name));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException(
                "La description de la race est obligatoire.",
                nameof(description));

        if (breedSectionId == Guid.Empty)
            throw new ArgumentException(
                "L'identifiant de la section est invalide.",
                nameof(breedSectionId));

        if (isFciRecognized && breedSectionId is null)
            throw new ArgumentException(
                "Une race reconnue par la FCI doit appartenir à une section FCI.",
                nameof(breedSectionId));

        if (!isFciRecognized && breedSectionId is not null)
            throw new ArgumentException(
                "Une race non reconnue par la FCI ne peut pas appartenir à une section FCI.",
                nameof(breedSectionId));
    }

    // Validation des intervalles numériques
    private static void ValidateRange(
        decimal? min,
        decimal? max,
        string minParameterName,
        string maxParameterName,
        bool allowZero = false)
    {
        if (min is not null &&
            (min < 0 || (!allowZero && min == 0)))
        {
            throw new ArgumentOutOfRangeException(
                minParameterName,
                "La valeur minimale est invalide.");
        }

        if (max is not null &&
            (max < 0 || (!allowZero && max == 0)))
        {
            throw new ArgumentOutOfRangeException(
                maxParameterName,
                "La valeur maximale est invalide.");
        }

        if (min is not null && max is not null && min > max)
        {
            throw new ArgumentException(
                "La valeur maximale doit être supérieure ou égale à la valeur minimale.",
                maxParameterName);
        }
    }
}