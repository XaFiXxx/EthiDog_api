using EthiDog.Api.Data;
using EthiDog.Api.Dtos.BreedGroup;
using EthiDog.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EthiDog.Api.Services;

public class BreedGroupService
{
    private readonly AppDbContext _appDbContext;

    public BreedGroupService(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<List<BreedGroupDto>> GetAllAsync()
    {
        var breedGroups = await _appDbContext.BreedGroups
            .OrderBy(group => group.FciGroupNumber)
            .Select(group => new BreedGroupDto
            {
                Id = group.Id,
                Name = group.Name,
                Slug = group.Slug,
                FciGroupNumber = group.FciGroupNumber,
                Description = group.Description,
                CreatedAt = group.CreatedAt,
                UpdatedAt = group.UpdatedAt
            })
            .ToListAsync();

        return breedGroups;
    }

    public async Task<BreedGroupDto?> GetByIdAsync(Guid id)
    {
        var breedGroup = await _appDbContext.BreedGroups
            .Select(group => new BreedGroupDto
            {
                Id = group.Id,
                Name = group.Name,
                Slug = group.Slug,
                FciGroupNumber = group.FciGroupNumber,
                Description = group.Description,
                CreatedAt = group.CreatedAt,
                UpdatedAt = group.UpdatedAt
            })
            .FirstOrDefaultAsync(group => group.Id == id);

        return breedGroup;
    }

    public async Task<BreedGroupDto?> GetBySlugAsync(string slug)
    {
        var breedGroup = await _appDbContext.BreedGroups
            .Select(group => new BreedGroupDto
            {
                Id = group.Id,
                Name = group.Name,
                Slug = group.Slug,
                FciGroupNumber = group.FciGroupNumber,
                Description = group.Description,
                CreatedAt = group.CreatedAt,
                UpdatedAt = group.UpdatedAt
            })
            .FirstOrDefaultAsync(group => group.Slug == slug);

        return breedGroup;
    }

    public async Task<BreedGroupDto> CreateBreedGroupAsync(
        CreateBreedGroupDto dto)
    {
        bool isGroupNumberTaken = await _appDbContext.BreedGroups
            .AnyAsync(group =>
                group.FciGroupNumber == dto.FciGroupNumber);

        if (isGroupNumberTaken)
        {
            throw new InvalidOperationException(
                "Un groupe avec ce numéro FCI existe déjà.");
        }

        var breedGroup = new BreedGroup(
            dto.Name,
            dto.FciGroupNumber,
            dto.Description
        );

        bool slugExists = await _appDbContext.BreedGroups
            .AnyAsync(group => group.Slug == breedGroup.Slug);

        if (slugExists)
        {
            throw new InvalidOperationException(
                "Un groupe avec ce slug existe déjà.");
        }

        _appDbContext.BreedGroups.Add(breedGroup);

        await _appDbContext.SaveChangesAsync();

        return new BreedGroupDto
        {
            Id = breedGroup.Id,
            Name = breedGroup.Name,
            Slug = breedGroup.Slug,
            FciGroupNumber = breedGroup.FciGroupNumber,
            Description = breedGroup.Description,
            CreatedAt = breedGroup.CreatedAt,
            UpdatedAt = breedGroup.UpdatedAt
        };
    }

    public async Task<BreedGroupDto?> UpdateBreedGroupAsync(
        Guid id,
        UpdateBreedGroupDto dto)
    {
        var breedGroup = await _appDbContext.BreedGroups
            .FirstOrDefaultAsync(group => group.Id == id);

        if (breedGroup == null)
        {
            return null;
        }

        bool isGroupNumberTaken = await _appDbContext.BreedGroups
            .AnyAsync(group =>
                group.FciGroupNumber == dto.FciGroupNumber
                && group.Id != id);

        if (isGroupNumberTaken)
        {
            throw new InvalidOperationException(
                "Un groupe avec ce numéro FCI existe déjà.");
        }

        breedGroup.Update(
            dto.Name,
            dto.FciGroupNumber,
            dto.Description
        );

        bool slugTaken = await _appDbContext.BreedGroups
            .AnyAsync(group => group.Slug == breedGroup.Slug && group.Id != id);
        
        if (slugTaken)
        {
            throw new InvalidOperationException(
                "Un groupe avec ce slug existe déjà.");
        }

        await _appDbContext.SaveChangesAsync();

        return new BreedGroupDto
        {
            Id = breedGroup.Id,
            Name = breedGroup.Name,
            Slug = breedGroup.Slug,
            FciGroupNumber = breedGroup.FciGroupNumber,
            Description = breedGroup.Description,
            CreatedAt = breedGroup.CreatedAt,
            UpdatedAt = breedGroup.UpdatedAt
        };
    }

    public async Task<bool> DeleteBreedGroupAsync(Guid id)
    {
        var breedGroup = await _appDbContext.BreedGroups
            .FirstOrDefaultAsync(group => group.Id == id);

        if (breedGroup == null)
        {
            return false;
        }

        bool hasSections = await _appDbContext.BreedSections
            .AnyAsync(section => section.BreedGroupId == id);

        if (hasSections)
        {
            throw new InvalidOperationException(
                "Impossible de supprimer un groupe contenant des sections.");
        }

        _appDbContext.BreedGroups.Remove(breedGroup);

        await _appDbContext.SaveChangesAsync();

        return true;
    }
}