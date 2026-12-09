using EthiDog.Api.Models.Enums;

namespace EthiDog.Api.Models;

public class BreedCharacteristic
{
    public Guid Id { get; private set; }
    public Guid DogBreedId { get; private set; }
    public DogBreed DogBreed { get; private set; } = null!;
    
    public int ActivityLevel { get; private set; }          
    public int MentalStimulationLevel { get; private set; }
    public int GroomingLevel          { get; private set; }
    public int SheddingLevel          { get; private set; }
    public int VocalizationLevel      { get; private set; }
    public int PreyDriveLevel         { get; private set; }
    public int SolitudeSensitivityLevel{ get; private set; }
    public int TrainingComplexityLevel{ get; private set; }

    public SizeCategory SizeCategory { get; private set; }
    
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }
    
    private BreedCharacteristic() {}

    public BreedCharacteristic(
        Guid dogBreedId,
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
        if (dogBreedId == Guid.Empty)
        {
            throw new ArgumentException(
                "L'identifiant de la race est obligatoire.",
                nameof(dogBreedId));
        }
        
        ValidateCharacteristics(
            activityLevel, 
            mentalStimulationLevel, 
            groomingLevel, 
            sheddingLevel, 
            vocalizationLevel, 
            preyDriveLevel, 
            solitudeSensitivityLevel, 
            trainingComplexityLevel, 
            sizeCategory);

        Id = Guid.NewGuid();

        DogBreedId = dogBreedId;
        
        ActivityLevel = activityLevel;
        MentalStimulationLevel = mentalStimulationLevel;
        GroomingLevel = groomingLevel;
        SheddingLevel = sheddingLevel;
        VocalizationLevel = vocalizationLevel;
        PreyDriveLevel = preyDriveLevel;
        SolitudeSensitivityLevel = solitudeSensitivityLevel;
        TrainingComplexityLevel = trainingComplexityLevel;

        SizeCategory = sizeCategory;


        CreatedAt = DateTimeOffset.UtcNow;
    }

    public void Update(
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
        ValidateCharacteristics(
            activityLevel, 
            mentalStimulationLevel, 
            groomingLevel, 
            sheddingLevel, 
            vocalizationLevel, 
            preyDriveLevel, 
            solitudeSensitivityLevel, 
            trainingComplexityLevel, 
            sizeCategory);
        
        ActivityLevel = activityLevel;
        MentalStimulationLevel = mentalStimulationLevel;
        GroomingLevel = groomingLevel;
        SheddingLevel = sheddingLevel;
        VocalizationLevel = vocalizationLevel;
        PreyDriveLevel = preyDriveLevel;
        SolitudeSensitivityLevel = solitudeSensitivityLevel;
        TrainingComplexityLevel = trainingComplexityLevel;

        SizeCategory = sizeCategory;

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    private static void ValidateLevel(int level, string parameterName)
    {
        if (level > 5 || level < 1)
        {
            throw new ArgumentOutOfRangeException(
                parameterName,
                "Le niveau doit être compris entre 1 et 5.");
        }
    }

    private static void ValidateCharacteristics(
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
        ValidateLevel(activityLevel, nameof(activityLevel));
        ValidateLevel(mentalStimulationLevel, nameof(mentalStimulationLevel));
        ValidateLevel(groomingLevel, nameof(groomingLevel));
        ValidateLevel(sheddingLevel, nameof(sheddingLevel));
        ValidateLevel(vocalizationLevel, nameof(vocalizationLevel));
        ValidateLevel(preyDriveLevel, nameof(preyDriveLevel));
        ValidateLevel(solitudeSensitivityLevel, nameof(solitudeSensitivityLevel));
        ValidateLevel(trainingComplexityLevel, nameof(trainingComplexityLevel));

        if (!Enum.IsDefined(sizeCategory))
        {
            throw new ArgumentOutOfRangeException(
                nameof(sizeCategory),
                "La catégorie de taille n'est pas valide.");
        }
    }
}