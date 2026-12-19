namespace EthiDog.Api.Dtos.BreedSection;

public class BreedSectionDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public int FciSectionNumber { get; set; }
    public string? Description { get; set; }
    public Guid BreedGroupId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}