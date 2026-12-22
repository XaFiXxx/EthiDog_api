using EthiDog.Api.Models.Enums;

namespace EthiDog.Api.Dtos.BreedCharacteristic;

public class BreedCharacteristicDto
{
    public Guid Id { get; set; }
    public Guid DogBreedId { get; set; }
    public int ActivityLevel { get; set; }
    public int MentalStimulationLevel { get; set; }
    public int GroomingLevel { get; set; }
    public int SheddingLevel { get; set; }
    public int VocalizationLevel { get; set; }
    public int PreyDriveLevel { get; set; }
    public int SolitudeSensitivityLevel { get; set; }
    public int TrainingComplexityLevel { get; set; }
    public SizeCategory SizeCategory { get; set; }
}