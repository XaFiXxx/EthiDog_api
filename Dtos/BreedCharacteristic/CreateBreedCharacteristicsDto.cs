using System.ComponentModel.DataAnnotations;
using EthiDog.Api.Models.Enums;

namespace EthiDog.Api.Dtos.BreedCharacteristic;

public class CreateBreedCharacteristicDto
{
    public Guid DogBreedId { get; set; }

    [Range(1, 5)]
    public int ActivityLevel { get; set; }

    [Range(1, 5)]
    public int MentalStimulationLevel { get; set; }

    [Range(1, 5)]
    public int GroomingLevel { get; set; }

    [Range(1, 5)]
    public int SheddingLevel { get; set; }

    [Range(1, 5)]
    public int VocalizationLevel { get; set; }

    [Range(1, 5)]
    public int PreyDriveLevel { get; set; }

    [Range(1, 5)]
    public int SolitudeSensitivityLevel { get; set; }

    [Range(1, 5)]
    public int TrainingComplexityLevel { get; set; }

    [EnumDataType(typeof(SizeCategory))]
    public SizeCategory SizeCategory { get; set; }
}