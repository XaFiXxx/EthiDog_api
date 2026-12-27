using EthiDog.Api.Data;
using EthiDog.Api.Dtos.BreedCharacteristic;
using Microsoft.EntityFrameworkCore;
using EthiDog.Api.Models;

namespace EthiDog.Api.Services;

public class BreedCharacteristicsService
{
    private readonly AppDbContext _appDbContext;

    public BreedCharacteristicsService(
        AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<BreedCharacteristicDto> CreateAsync(
        CreateBreedCharacteristicDto dto)
    {
        bool dogBreedExists = await _appDbContext.DogBreeds
            .AnyAsync(breed => breed.Id == dto.DogBreedId);

        if (!dogBreedExists)
        {
            throw new InvalidOperationException(
                "La race est introuvable."
                );
        }
        
        bool characteristicsExist = await _appDbContext.BreedCharacteristics
            .AnyAsync(characteristic => characteristic.DogBreedId == dto.DogBreedId);

        if (characteristicsExist)
        {
            throw new InvalidOperationException(
                "Cette race possède déjà des caractéristiques.");
        }

        var breedCharacteristics = new BreedCharacteristic(
            dto.DogBreedId,
            dto.ActivityLevel,
            dto.MentalStimulationLevel,
            dto.GroomingLevel,
            dto.SheddingLevel,
            dto.VocalizationLevel,
            dto.PreyDriveLevel,
            dto.SolitudeSensitivityLevel,
            dto.TrainingComplexityLevel,
            dto.SizeCategory);

        _appDbContext.BreedCharacteristics.Add(breedCharacteristics);

        await _appDbContext.SaveChangesAsync();

        return MapToDto(breedCharacteristics);
    }

    public async Task<BreedCharacteristicDto?> UpdateAsync(
        Guid id,
        UpdateBreedCharacteristicDto dto)
    {
        var breedCharacteristics = await _appDbContext.BreedCharacteristics
            .FirstOrDefaultAsync(charac => charac.Id == id);

        if (breedCharacteristics == null)
        {
            return null;
        }
        
        breedCharacteristics.Update(
            dto.ActivityLevel,
            dto.MentalStimulationLevel,
            dto.GroomingLevel,
            dto.SheddingLevel,
            dto.VocalizationLevel,
            dto.PreyDriveLevel,
            dto.SolitudeSensitivityLevel,
            dto.TrainingComplexityLevel,
            dto.SizeCategory);

        await _appDbContext.SaveChangesAsync();

        return MapToDto(breedCharacteristics);
    }

    public async Task<bool> DeleteAsync(
        Guid id)
    {
        var breedCharacteristics = await _appDbContext.BreedCharacteristics
            .Include(charac => charac.DogBreed)
            .FirstOrDefaultAsync(charac => charac.Id == id);

        if (breedCharacteristics == null)
        {
            return false;
        }

        if (breedCharacteristics.DogBreed.IsPublished)
        {
            throw new InvalidOperationException(
                "Impossible de supprimer les caractéristiques d'une race publiée."
            );
        }

        _appDbContext.Remove(breedCharacteristics);

        await _appDbContext.SaveChangesAsync();

        return true;
    }

    private BreedCharacteristicDto MapToDto(BreedCharacteristic breedCharacteristics)
    {
        return new BreedCharacteristicDto{
            Id = breedCharacteristics.Id,
            DogBreedId = breedCharacteristics.DogBreedId,
            ActivityLevel = breedCharacteristics.ActivityLevel,
            MentalStimulationLevel = breedCharacteristics.MentalStimulationLevel,
            GroomingLevel = breedCharacteristics.GroomingLevel,
            SheddingLevel = breedCharacteristics.SheddingLevel,
            VocalizationLevel = breedCharacteristics.VocalizationLevel,
            PreyDriveLevel = breedCharacteristics.PreyDriveLevel,
            SolitudeSensitivityLevel = breedCharacteristics.SolitudeSensitivityLevel,
            TrainingComplexityLevel = breedCharacteristics.TrainingComplexityLevel,
            SizeCategory = breedCharacteristics.SizeCategory
        };
    }
}