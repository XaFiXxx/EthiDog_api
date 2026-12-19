using EthiDog.Api.Data;
using EthiDog.Api.Dtos.BreedSection;
using EthiDog.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EthiDog.Api.Services;

public class BreedSectionService
{
    private readonly AppDbContext _appDbContext;

    public BreedSectionService(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<List<BreedSectionDto>> GetAllAsync()
    {
        var breedSections = await _appDbContext.BreedSections
            .OrderBy(section => section.BreedGroup.FciGroupNumber)
            .ThenBy(section => section.FciSectionNumber)
            .Select(section => new BreedSectionDto
            {
                Id = section.Id,
                Name = section.Name,
                Slug = section.Slug,
                FciSectionNumber = section.FciSectionNumber,
                Description = section.Description,
                BreedGroupId = section.BreedGroupId,
                CreatedAt = section.CreatedAt,
                UpdatedAt = section.UpdatedAt
            })
            .ToListAsync();

        return breedSections;
    }

    public async Task<BreedSectionDto?> GetByIdAsync(Guid id)
    {
        var breedSection = await _appDbContext.BreedSections
            .Select(section => new BreedSectionDto
            {
                Id = section.Id,
                Name = section.Name,
                Slug = section.Slug,
                FciSectionNumber = section.FciSectionNumber,
                Description = section.Description,
                BreedGroupId = section.BreedGroupId,
                CreatedAt = section.CreatedAt,
                UpdatedAt = section.UpdatedAt
            })
            .FirstOrDefaultAsync(section => section.Id == id);

        return breedSection;
    }

    public async Task<BreedSectionDto> CreateBreedSectionAsync(
        CreateBreedSectionDto dto)
    {
        bool parentGroupExists = await _appDbContext.BreedGroups
            .AnyAsync(group => group.Id == dto.BreedGroupId);

        if (!parentGroupExists)
        {
            throw new InvalidOperationException(
                "Le groupe FCI sélectionné n'existe pas.");
        }

        bool isSectionNumberTaken = await _appDbContext.BreedSections
            .AnyAsync(section =>
                section.BreedGroupId == dto.BreedGroupId
                && section.FciSectionNumber == dto.FciSectionNumber);

        if (isSectionNumberTaken)
        {
            throw new InvalidOperationException(
                "Une section avec ce numéro FCI existe déjà dans ce groupe.");
        }

        var breedSection = new BreedSection(
            dto.Name,
            dto.FciSectionNumber,
            dto.BreedGroupId,
            dto.Description
        );

        bool isSectionSlugTaken = await _appDbContext.BreedSections
            .AnyAsync(section =>
                section.BreedGroupId == dto.BreedGroupId
                && section.Slug == breedSection.Slug);

        if (isSectionSlugTaken)
        {
            throw new InvalidOperationException(
                "Une section avec ce slug existe déjà dans ce groupe.");
        }

        _appDbContext.BreedSections.Add(breedSection);

        await _appDbContext.SaveChangesAsync();

        return new BreedSectionDto
        {
            Id = breedSection.Id,
            Name = breedSection.Name,
            Slug = breedSection.Slug,
            FciSectionNumber = breedSection.FciSectionNumber,
            Description = breedSection.Description,
            BreedGroupId = breedSection.BreedGroupId,
            CreatedAt = breedSection.CreatedAt,
            UpdatedAt = breedSection.UpdatedAt
        };
    }

    public async Task<BreedSectionDto?> UpdateBreedSectionAsync(
        Guid id,
        UpdateBreedSectionDto dto)
    {
        var breedSection = await _appDbContext.BreedSections
            .FirstOrDefaultAsync(section => section.Id == id);

        if (breedSection == null)
        {
            return null;
        }

        bool parentGroupExists = await _appDbContext.BreedGroups
            .AnyAsync(group => group.Id == dto.BreedGroupId);

        if (!parentGroupExists)
        {
            throw new InvalidOperationException(
                "Le groupe FCI sélectionné n'existe pas.");
        }

        bool isSectionNumberTaken = await _appDbContext.BreedSections
            .AnyAsync(section =>
                section.BreedGroupId == dto.BreedGroupId
                && section.FciSectionNumber == dto.FciSectionNumber
                && section.Id != id);

        if (isSectionNumberTaken)
        {
            throw new InvalidOperationException(
                "Une section avec ce numéro FCI existe déjà dans ce groupe.");
        }

        breedSection.Update(
            dto.Name,
            dto.FciSectionNumber,
            dto.BreedGroupId,
            dto.Description
        );

        bool isSectionSlugTaken = await _appDbContext.BreedSections
            .AnyAsync(section =>
                section.BreedGroupId == dto.BreedGroupId
                && section.Slug == breedSection.Slug
                && section.Id != id);

        if (isSectionSlugTaken)
        {
            throw new InvalidOperationException(
                "Une section avec ce slug existe déjà dans ce groupe.");
        }

        await _appDbContext.SaveChangesAsync();

        return new BreedSectionDto
        {
            Id = breedSection.Id,
            Name = breedSection.Name,
            Slug = breedSection.Slug,
            FciSectionNumber = breedSection.FciSectionNumber,
            Description = breedSection.Description,
            BreedGroupId = breedSection.BreedGroupId,
            CreatedAt = breedSection.CreatedAt,
            UpdatedAt = breedSection.UpdatedAt
        };
    }

    public async Task<bool> DeleteSectionAsync(Guid id)
    {
        var breedSection = await _appDbContext.BreedSections
            .FirstOrDefaultAsync(section => section.Id == id);

        if (breedSection == null)
        {
            return false;
        }

        var hasBreeds = await _appDbContext.DogBreeds
            .AnyAsync(breed => breed.BreedSectionId == breedSection.Id);

        if (hasBreeds)
        {
            throw new InvalidOperationException(
                "Impossible de supprimer une section contenant des races.");
        }

        _appDbContext.BreedSections.Remove(breedSection);

        await _appDbContext.SaveChangesAsync();

        return true;
    }
}