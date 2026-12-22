using EthiDog.Api.Dtos.BreedImage;
using EthiDog.Api.Dtos.BreedCharacteristic;

namespace EthiDog.Api.Dtos.DogBreed;

public class DogBreedListDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? OriginCountry { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsFciRecognized { get; set; }
    
    public Guid? BreedSectionId { get; set; }
    
    public BreedCharacteristicDto? Characteristics { get; set; }

    public List<BreedImageDto> Images { get; set; } = [];
    
    public bool IsPublished { get; set; }
}