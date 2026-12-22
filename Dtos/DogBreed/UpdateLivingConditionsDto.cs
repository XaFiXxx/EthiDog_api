namespace EthiDog.Api.Dtos.DogBreed;

public class UpdateLivingConditionsDto
{
    public string? LivingConditions { get; set; }
    public string? ChildrenCompatibility { get; set; }
    public string? DogsCompatibility { get; set; }
    public string? OtherAnimalsCompatibility { get; set; }
}