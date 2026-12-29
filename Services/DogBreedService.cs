
using EthiDog.Api.Data;
using EthiDog.Api.Dtos.DogBreed;
using EthiDog.Api.Dtos.BreedImage;
using EthiDog.Api.Dtos.BreedCharacteristic;
using EthiDog.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EthiDog.Api.Services;

public class DogBreedService
{
    private readonly AppDbContext _appDbContext;
    private readonly ImageService _imageService;

    public DogBreedService(
        AppDbContext appDbContext,
        ImageService imageService)
    {
        _appDbContext = appDbContext;
        _imageService = imageService;
    }

    public async Task<List<DogBreedListDto>> GetAllAsync()
    {
        return await _appDbContext.DogBreeds
            .OrderBy(breed => breed.Name)
            .Select(breed => new DogBreedListDto
            {
                Id = breed.Id,
                Name = breed.Name,
                Slug = breed.Slug,
                OriginCountry = breed.OriginCountry,
                Description = breed.Description,
                IsFciRecognized = breed.IsFciRecognized,
                BreedSectionId = breed.BreedSectionId,
                IsPublished = breed.IsPublished,

                Characteristics = breed.Characteristics == null
                    ? null
                    : new BreedCharacteristicDto
                    {
                        Id = breed.Characteristics.Id,
                        DogBreedId = breed.Characteristics.DogBreedId,
                        ActivityLevel = breed.Characteristics.ActivityLevel,
                        MentalStimulationLevel = breed.Characteristics.MentalStimulationLevel,
                        GroomingLevel = breed.Characteristics.GroomingLevel,
                        SheddingLevel = breed.Characteristics.SheddingLevel,
                        VocalizationLevel = breed.Characteristics.VocalizationLevel,
                        PreyDriveLevel = breed.Characteristics.PreyDriveLevel,
                        SolitudeSensitivityLevel = breed.Characteristics.SolitudeSensitivityLevel,
                        TrainingComplexityLevel = breed.Characteristics.TrainingComplexityLevel,
                        SizeCategory = breed.Characteristics.SizeCategory
                    },

                Images = breed.Images
                    .Select(image => new BreedImageDto
                    {
                        Id = image.Id,
                        DogBreedId = image.DogBreedId,
                        FilePath = image.FilePath,
                        AltText = image.AltText,
                        IsPrimary = image.IsPrimary
                    })
                    .ToList()
            })
            .ToListAsync();
    }

    public async Task<DogBreedDto?> GetByIdAsync(Guid id)
    {
        var query = _appDbContext.DogBreeds
            .Where(breed => breed.Id == id);

        return await ProjectDogBreeds(query)
            .FirstOrDefaultAsync();
    }

    public async Task<DogBreedDto?> GetBySlugAsync(string slug)
    {
        var query = _appDbContext.DogBreeds
            .Where(breed => breed.Slug == slug);

        return await ProjectDogBreeds(query)
            .FirstOrDefaultAsync();
    }

    public async Task<DogBreedDto> CreateDogBreedAsync(
        CreateDogBreedDto dto)
    {
        if (dto.BreedSectionId.HasValue)
        {
            bool parentSectionExists = await _appDbContext.BreedSections
                .AnyAsync(section => section.Id == dto.BreedSectionId);

            if (!parentSectionExists)
            {
                throw new InvalidOperationException(
                    "La section sélectionnée n'existe pas.");
            }
        }

        var dogBreed = new DogBreed(
            dto.Name,
            dto.Description,
            dto.IsFciRecognized,
            dto.BreedSectionId,
            dto.OriginCountry);

        bool slugExists = await _appDbContext.DogBreeds
            .AnyAsync(breed => breed.Slug == dogBreed.Slug);

        if (slugExists)
        {
            throw new InvalidOperationException(
                "Une race avec ce slug existe déjà.");
        }

        _appDbContext.DogBreeds.Add(dogBreed);

        await _appDbContext.SaveChangesAsync();

        return MapToDto(dogBreed);
    }
    
    public async Task<DogBreedDto?> UpdateGeneralInformationAsync(
        Guid id,
        UpdateGeneralInformationDto dto)
    {
        var dogBreed = await _appDbContext.DogBreeds
            .Include(breed => breed.Characteristics)
            .Include(breed => breed.Images)
            .FirstOrDefaultAsync(breed => breed.Id == id);

        if (dogBreed == null)
        {
            return null;
        }
        
        if (dto.BreedSectionId.HasValue)
        {
            bool parentSectionExists = await _appDbContext.BreedSections
                .AnyAsync(section => section.Id == dto.BreedSectionId);

            if (!parentSectionExists)
            {
                throw new InvalidOperationException(
                    "La section sélectionnée n'existe pas.");
            }
        }
        
        dogBreed.UpdateGeneralInformation(
            dto.Name,
            dto.Description,
            dto.OriginCountry,
            dto.IsFciRecognized,
            dto.BreedSectionId
            );

        bool isSlugTaken = await _appDbContext.DogBreeds
            .AnyAsync(breed => breed.Slug == dogBreed.Slug && breed.Id != id);

        if (isSlugTaken)
        {
            throw new InvalidOperationException(
                "Une race avec ce Slug existe déjà.");
        }

        await _appDbContext.SaveChangesAsync();

        return MapToDto(dogBreed);
    }
    
    public async Task<DogBreedDto?> UpdateBehaviorAsync(
        Guid id,
        UpdateBehaviorDto dto)
    {
        var dogBreed = await _appDbContext.DogBreeds
            .Include(breed => breed.Characteristics)
            .Include(breed => breed.Images)
            .FirstOrDefaultAsync(breed => breed.Id == id);

        if (dogBreed == null)
        {
            return null;
        }
        
        dogBreed.UpdateBehavior(
            dto.History,
            dto.Temperament,
            dto.CommonMisconceptions
            );

        await _appDbContext.SaveChangesAsync();

        return MapToDto(dogBreed);
    }

    public async Task<DogBreedDto?> UpdateNeedsAndEducationAsync(
        Guid id,
        UpdateNeedsAndEducationDto dto)
    {
        var dogBreed = await _appDbContext.DogBreeds
            .Include(breed => breed.Characteristics)
            .Include(breed => breed.Images)
            .FirstOrDefaultAsync(breed => breed.Id == id);

        if (dogBreed == null)
        {
            return null;
        }
        
        dogBreed.UpdateNeedsAndEducation(
            dto.ExerciseNeeds,
            dto.MentalNeeds,
            dto.EducationAdvice,
            dto.SocializationAdvice);

        await _appDbContext.SaveChangesAsync();

        return MapToDto(dogBreed);
    }

    public async Task<DogBreedDto?> UpdateLivingConditionsAsync(
        Guid id,
        UpdateLivingConditionsDto dto)
    {
        var dogBreed = await _appDbContext.DogBreeds
            .Include(breed => breed.Characteristics)
            .Include(breed => breed.Images)
            .FirstOrDefaultAsync(breed => breed.Id == id);

        if (dogBreed == null)
        {
            return null;
        }
        
        dogBreed.UpdateLivingConditions(
            dto.LivingConditions,
            dto.ChildrenCompatibility,
            dto.DogsCompatibility,
            dto.OtherAnimalsCompatibility);

        await _appDbContext.SaveChangesAsync();

        return MapToDto(dogBreed);
    }

    public async Task<DogBreedDto?> UpdateHealthAndGroomingAsync(
        Guid id,
        UpdateHealthAndGroomingDto dto)
    {
        var dogBreed = await _appDbContext.DogBreeds
            .Include(breed => breed.Characteristics)
            .Include(breed => breed.Images)
            .FirstOrDefaultAsync(breed => breed.Id == id);

        if (dogBreed == null)
        {
            return null;
        }
        
        dogBreed.UpdateHealthAndGrooming(
            dto.HealthInformation,
            dto.GroomingAdvice);

        await _appDbContext.SaveChangesAsync();

        return MapToDto(dogBreed);
    }

    public async Task<DogBreedDto?> UpdateAdoptionInformationAsync(
        Guid id,
        UpdateAdoptionInformationDto dto)
    {
        var dogBreed = await _appDbContext.DogBreeds
            .Include(breed => breed.Characteristics)
            .Include(breed => breed.Images)
            .FirstOrDefaultAsync(breed => breed.Id == id);

        if (dogBreed == null)
        {
            return null;
        }
        
        dogBreed.UpdateAdoptionInformation(
            dto.IdealOwnerProfile,
            dto.PointsOfVigilance,
            dto.AdoptionAdvice,
            dto.ReasonsToAdopt,
            dto.ReasonsNotToAdopt);

        await _appDbContext.SaveChangesAsync();

        return MapToDto(dogBreed);
    }

    public async Task<DogBreedDto?> UpdatePhysicalAppearanceAsync(
        Guid id,
        UpdatePhysicalAppearanceDto dto)
    {
        var dogBreed = await _appDbContext.DogBreeds
            .Include(breed => breed.Characteristics)
            .Include(breed => breed.Images)
            .FirstOrDefaultAsync(breed => breed.Id == id);

        if (dogBreed == null)
        {
            return null;
        }
        
        dogBreed.UpdatePhysicalAppearance(
            dto.PhysicalAppearance,
            dto.CoatType,
            dto.CoatColors);

        await _appDbContext.SaveChangesAsync();

        return MapToDto(dogBreed);
    }

    public async Task<DogBreedDto?> UpdatePhysicalCharacteristicsAsync(
        Guid id,
        UpdatePhysicalCharacteristicsDto dto)
    {
        var dogBreed = await _appDbContext.DogBreeds
            .Include(breed => breed.Characteristics)
            .Include(breed => breed.Images)
            .FirstOrDefaultAsync(breed => breed.Id == id);

        if (dogBreed == null)
        {
            return null;
        }
        
        dogBreed.UpdatePhysicalCharacteristics(
            dto.MaleHeightMinCm,
            dto.MaleHeightMaxCm,
            dto.FemaleHeightMinCm,
            dto.FemaleHeightMaxCm,
            dto.MaleWeightMinKg,
            dto.MaleWeightMaxKg,
            dto.FemaleWeightMinKg,
            dto.FemaleWeightMaxKg,
            dto.LifeExpectancyMin,
            dto.LifeExpectancyMax);

        await _appDbContext.SaveChangesAsync();

        return MapToDto(dogBreed);
    }

    public async Task<DogBreedDto?> UpdateBudgetAsync(
        Guid id,
        UpdateBudgetDto dto)
    {
        var dogBreed = await _appDbContext.DogBreeds
            .Include(breed => breed.Characteristics)
            .Include(breed => breed.Images)
            .FirstOrDefaultAsync(breed => breed.Id == id);

        if (dogBreed == null)
        {
            return null;
        }
        
        dogBreed.UpdateBudget(
            dto.PurchasePriceMin,
            dto.PurchasePriceMax,
            dto.MonthlyCostMin,
            dto.MonthlyCostMax,
            dto.BudgetAdvice);

        await _appDbContext.SaveChangesAsync();

        return MapToDto(dogBreed);
    }

    public async Task<DogBreedDto?> SetPrimaryImageAsync(
        Guid id,
        Guid imageId)
    {
        var dogBreed = await _appDbContext.DogBreeds
            .Include(breed => breed.Characteristics)
            .Include(breed => breed.Images)
            .FirstOrDefaultAsync(breed => breed.Id == id);

        if (dogBreed == null)
        {
            return null;
        }
        
        dogBreed.SetPrimaryImage(imageId);

        await _appDbContext.SaveChangesAsync();

        return MapToDto(dogBreed);
    }

    public async Task<DogBreedDto?> PublishAsync(Guid id)
    {
        var dogBreed = await _appDbContext.DogBreeds
            .Include(breed => breed.Characteristics)
            .Include(breed => breed.Images)
            .FirstOrDefaultAsync(breed => breed.Id == id);

        if (dogBreed == null)
        {
            return null;
        }
        
        dogBreed.Publish();

        await _appDbContext.SaveChangesAsync();

        return MapToDto(dogBreed);
    }

    public async Task<DogBreedDto?> UnpublishAsync(Guid id)
    {
        var dogBreed = await _appDbContext.DogBreeds
            .Include(breed => breed.Characteristics)
            .Include(breed => breed.Images)
            .FirstOrDefaultAsync(breed => breed.Id == id);

        if (dogBreed == null)
        {
            return null;
        }
        
        dogBreed.Unpublish();

        await _appDbContext.SaveChangesAsync();

        return MapToDto(dogBreed);
    }

    public async Task<bool> DeleteDogBreedAsync(Guid id)
    {
        var dogBreed = await _appDbContext.DogBreeds
            .Include(breed => breed.Characteristics)
            .Include(breed => breed.Images)
            .FirstOrDefaultAsync(breed => breed.Id == id);

        if (dogBreed == null)
        {
            return false;
        }
        
        var imagePaths = dogBreed.Images
            .Select(image => image.FilePath)
            .ToList();

        _appDbContext.Remove(dogBreed);

        await _appDbContext.SaveChangesAsync();

        for (var i = 0; i < imagePaths.Count; i++)
        {
            _imageService.DeleteImage(imagePaths[i]);
        }

        return true;
    }
    
    // METHODES PRIVATE
    private IQueryable<DogBreedDto> ProjectDogBreeds(
        IQueryable<DogBreed> query)
    {
        return query.Select(breed => new DogBreedDto
        {
            Id = breed.Id,
            Name = breed.Name,
            Slug = breed.Slug,
            OriginCountry = breed.OriginCountry,
            Description = breed.Description,
            IsFciRecognized = breed.IsFciRecognized,
            BreedSectionId = breed.BreedSectionId,

            History = breed.History,
            Temperament = breed.Temperament,
            CommonMisconceptions = breed.CommonMisconceptions,

            ExerciseNeeds = breed.ExerciseNeeds,
            MentalNeeds = breed.MentalNeeds,
            EducationAdvice = breed.EducationAdvice,
            SocializationAdvice = breed.SocializationAdvice,

            LivingConditions = breed.LivingConditions,
            ChildrenCompatibility = breed.ChildrenCompatibility,
            DogsCompatibility = breed.DogsCompatibility,
            OtherAnimalsCompatibility = breed.OtherAnimalsCompatibility,

            HealthInformation = breed.HealthInformation,
            GroomingAdvice = breed.GroomingAdvice,

            IdealOwnerProfile = breed.IdealOwnerProfile,
            PointsOfVigilance = breed.PointsOfVigilance,
            AdoptionAdvice = breed.AdoptionAdvice,
            ReasonsToAdopt = breed.ReasonsToAdopt,
            ReasonsNotToAdopt = breed.ReasonsNotToAdopt,

            PhysicalAppearance = breed.PhysicalAppearance,
            CoatType = breed.CoatType,
            CoatColors = breed.CoatColors,

            MaleHeightMinCm = breed.MaleHeightMinCm,
            MaleHeightMaxCm = breed.MaleHeightMaxCm,

            FemaleHeightMinCm = breed.FemaleHeightMinCm,
            FemaleHeightMaxCm = breed.FemaleHeightMaxCm,

            MaleWeightMinKg = breed.MaleWeightMinKg,
            MaleWeightMaxKg = breed.MaleWeightMaxKg,

            FemaleWeightMinKg = breed.FemaleWeightMinKg,
            FemaleWeightMaxKg = breed.FemaleWeightMaxKg,

            LifeExpectancyMin = breed.LifeExpectancyMin,
            LifeExpectancyMax = breed.LifeExpectancyMax,

            PurchasePriceMin = breed.PurchasePriceMin,
            PurchasePriceMax = breed.PurchasePriceMax,

            MonthlyCostMin = breed.MonthlyCostMin,
            MonthlyCostMax = breed.MonthlyCostMax,
            BudgetAdvice = breed.BudgetAdvice,

            Characteristics = breed.Characteristics == null
                ? null
                : new BreedCharacteristicDto
                {
                    Id = breed.Characteristics.Id,
                    DogBreedId = breed.Characteristics.DogBreedId,
                    ActivityLevel = breed.Characteristics.ActivityLevel,
                    MentalStimulationLevel = breed.Characteristics.MentalStimulationLevel,
                    GroomingLevel = breed.Characteristics.GroomingLevel,
                    SheddingLevel = breed.Characteristics.SheddingLevel,
                    VocalizationLevel = breed.Characteristics.VocalizationLevel,
                    PreyDriveLevel = breed.Characteristics.PreyDriveLevel,
                    SolitudeSensitivityLevel = breed.Characteristics.SolitudeSensitivityLevel,
                    TrainingComplexityLevel = breed.Characteristics.TrainingComplexityLevel,
                    SizeCategory = breed.Characteristics.SizeCategory
                },

            Images = breed.Images
                .Select(image => new BreedImageDto
                {
                    Id = image.Id,
                    DogBreedId = image.DogBreedId,
                    FilePath = image.FilePath,
                    AltText = image.AltText,
                    IsPrimary = image.IsPrimary
                })
                .ToList(),

            IsPublished = breed.IsPublished,
            CreatedAt = breed.CreatedAt,
            UpdatedAt = breed.UpdatedAt
        });
    }

    private DogBreedDto MapToDto(DogBreed breed)
    {
        return new DogBreedDto
        {
            Id = breed.Id,
            Name = breed.Name,
            Slug = breed.Slug,
            OriginCountry = breed.OriginCountry,
            Description = breed.Description,
            IsFciRecognized = breed.IsFciRecognized,
            BreedSectionId = breed.BreedSectionId,

            History = breed.History,
            Temperament = breed.Temperament,
            CommonMisconceptions = breed.CommonMisconceptions,

            ExerciseNeeds = breed.ExerciseNeeds,
            MentalNeeds = breed.MentalNeeds,
            EducationAdvice = breed.EducationAdvice,
            SocializationAdvice = breed.SocializationAdvice,

            LivingConditions = breed.LivingConditions,
            ChildrenCompatibility = breed.ChildrenCompatibility,
            DogsCompatibility = breed.DogsCompatibility,
            OtherAnimalsCompatibility = breed.OtherAnimalsCompatibility,

            HealthInformation = breed.HealthInformation,
            GroomingAdvice = breed.GroomingAdvice,

            IdealOwnerProfile = breed.IdealOwnerProfile,
            PointsOfVigilance = breed.PointsOfVigilance,
            AdoptionAdvice = breed.AdoptionAdvice,
            ReasonsToAdopt = breed.ReasonsToAdopt,
            ReasonsNotToAdopt = breed.ReasonsNotToAdopt,

            PhysicalAppearance = breed.PhysicalAppearance,
            CoatType = breed.CoatType,
            CoatColors = breed.CoatColors,

            MaleHeightMinCm = breed.MaleHeightMinCm,
            MaleHeightMaxCm = breed.MaleHeightMaxCm,

            FemaleHeightMinCm = breed.FemaleHeightMinCm,
            FemaleHeightMaxCm = breed.FemaleHeightMaxCm,

            MaleWeightMinKg = breed.MaleWeightMinKg,
            MaleWeightMaxKg = breed.MaleWeightMaxKg,

            FemaleWeightMinKg = breed.FemaleWeightMinKg,
            FemaleWeightMaxKg = breed.FemaleWeightMaxKg,

            LifeExpectancyMin = breed.LifeExpectancyMin,
            LifeExpectancyMax = breed.LifeExpectancyMax,

            PurchasePriceMin = breed.PurchasePriceMin,
            PurchasePriceMax = breed.PurchasePriceMax,

            MonthlyCostMin = breed.MonthlyCostMin,
            MonthlyCostMax = breed.MonthlyCostMax,
            BudgetAdvice = breed.BudgetAdvice,

            Characteristics = breed.Characteristics == null
                ? null
                : new BreedCharacteristicDto
                {
                    Id = breed.Characteristics.Id,
                    DogBreedId = breed.Characteristics.DogBreedId,
                    ActivityLevel = breed.Characteristics.ActivityLevel,
                    MentalStimulationLevel = breed.Characteristics.MentalStimulationLevel,
                    GroomingLevel = breed.Characteristics.GroomingLevel,
                    SheddingLevel = breed.Characteristics.SheddingLevel,
                    VocalizationLevel = breed.Characteristics.VocalizationLevel,
                    PreyDriveLevel = breed.Characteristics.PreyDriveLevel,
                    SolitudeSensitivityLevel = breed.Characteristics.SolitudeSensitivityLevel,
                    TrainingComplexityLevel = breed.Characteristics.TrainingComplexityLevel,
                    SizeCategory = breed.Characteristics.SizeCategory
                },

            Images = breed.Images
                .Select(image => new BreedImageDto
                {
                    Id = image.Id,
                    DogBreedId = image.DogBreedId,
                    FilePath = image.FilePath,
                    AltText = image.AltText,
                    IsPrimary = image.IsPrimary
                })
                .ToList(),

            IsPublished = breed.IsPublished,
            CreatedAt = breed.CreatedAt,
            UpdatedAt = breed.UpdatedAt
        };
    }
}
