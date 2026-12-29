using EthiDog.Api.Data;
using EthiDog.Api.Dtos.BreedImage;
using Microsoft.EntityFrameworkCore;
using EthiDog.Api.Models;

namespace EthiDog.Api.Services;

public class BreedImageService
{
    private readonly AppDbContext _appDbContext;
    private readonly ImageService _imageService;

    public BreedImageService(
        AppDbContext appDbContext,
        ImageService imageService)
    {
        _appDbContext = appDbContext;
        _imageService = imageService;
    }

    public async Task<BreedImageDto> UploadAsync(
        CreateBreedImageDto dto)
    {
        var dogBreed = await _appDbContext.DogBreeds
            .FirstOrDefaultAsync(breed => breed.Id == dto.DogBreedId);

        if (dogBreed is null)
        {
            throw new ArgumentException(
                "La race demandée n'existe pas.");
        }

        var imagePath = await _imageService.UploadAsync(
            dto.File,
            dogBreed.Slug);

        BreedImage dogBreedImage;

        try
        {
            dogBreedImage = new BreedImage(
                dto.DogBreedId,
                imagePath,
                dto.AltText);

            _appDbContext.BreedImages.Add(dogBreedImage);

            await _appDbContext.SaveChangesAsync();
        }
        catch
        {
            _imageService.DeleteImage(imagePath);
            throw;
        }

        return new BreedImageDto
        {
            Id = dogBreedImage.Id,
            DogBreedId = dogBreedImage.DogBreedId,
            FilePath = dogBreedImage.FilePath,
            AltText = dogBreedImage.AltText,
            IsPrimary = dogBreedImage.IsPrimary
        };
    }

    public async Task<BreedImageDto?> UpdateAsync(
        Guid id,
        UpdateBreedImageDto dto)
    {
        var image = await _appDbContext.BreedImages
            .Include(image => image.DogBreed)
            .FirstOrDefaultAsync(image => image.Id == id);

        if (image is null)
        {
            return null;
        }

        var oldImagePath = image.FilePath;

        string? newImagePath = null;

        try
        {
            if (dto.File != null)
            {
                newImagePath = await _imageService.UploadAsync(
                    dto.File, image.DogBreed.Slug);

                image.UpdateFilePath(newImagePath);
            }

            image.UpdateAltText(dto.AltText);

            await _appDbContext.SaveChangesAsync();
        }
        catch
        {
            if (newImagePath != null)
            {
                _imageService.DeleteImage(newImagePath);
            }

            throw;
        }

        if (newImagePath != null)
        {
            _imageService.DeleteImage(oldImagePath);
        }

        return new BreedImageDto
        {
            Id = image.Id,
            DogBreedId = image.DogBreedId,
            FilePath = image.FilePath,
            AltText = image.AltText,
            IsPrimary = image.IsPrimary
        };
    }

    public async Task<bool> DeleteAsync(
        Guid id)
    {
        var image = await _appDbContext.BreedImages
            .Include(image => image.DogBreed)
            .FirstOrDefaultAsync(image => image.Id == id);

        if (image is null)
        {
            return false;
        }

        if (image.IsPrimary && image.DogBreed.IsPublished)
        {
            throw new InvalidOperationException(
                "Impossible de supprimer l'image principale d'une race publiée.");
        }

        var path = image.FilePath;

        _appDbContext.Remove(image);

        await _appDbContext.SaveChangesAsync();

        _imageService.DeleteImage(path);

        return true;
    }
}