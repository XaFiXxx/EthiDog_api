namespace EthiDog.Api.Dtos.DogBreed;

public class UpdateAdoptionInformationDto
{
    public string? IdealOwnerProfile { get; set; }
    public string? PointsOfVigilance { get; set; }
    public string? AdoptionAdvice { get; set; }
    public string? ReasonsToAdopt { get; set; }
    public string? ReasonsNotToAdopt { get; set; }
}