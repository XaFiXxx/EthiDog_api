using EthiDog.Api.Services;
using EthiDog.Api.Dtos.DogBreed;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace EthiDog.Api.Controllers;

[ApiController]
[Route("api/dog-breeds")]
[Authorize(Roles = "Admin")]
[AutoValidateAntiforgeryToken]
public class DogBreedController : ControllerBase
{
    private readonly DogBreedService _breedService;

    public DogBreedController(DogBreedService dogBreedService)
    {
        _breedService = dogBreedService;
    }

    [HttpGet]
    public async Task<ActionResult<List<DogBreedListDto>>> GetAll()
    {
        var result = await _breedService.GetAllAsync();

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DogBreedDto>> GetById(Guid id)
    {
        var result = await _breedService.GetByIdAsync(id);

        if (result is null)
        {
            return NotFound(new { message = "Race introuvable." });
        }

        return Ok(result);
    }

    [HttpGet("{slug}")]
    public async Task<ActionResult<DogBreedDto>> GetBySlug(string slug)
    {
        var result = await _breedService.GetBySlugAsync(slug);

        if (result is null)
        {
            return NotFound(new { message = "Race introuvable." });
        }

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<DogBreedDto>> Create(CreateDogBreedDto dto)
    {
        try
        {
            var result = await _breedService.CreateDogBreedAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id },
                result
            );
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}/general-information")]
    public async Task<ActionResult<DogBreedDto>> UpdateGeneralInformation(
        Guid id,
        UpdateGeneralInformationDto dto)
    {
        try
        {
            var result = await _breedService.UpdateGeneralInformationAsync(id, dto);

            if (result is null)
            {
                return NotFound(new { message = "Race introuvable." });
            }

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}/behavior")]
    public async Task<ActionResult<DogBreedDto>> UpdateBehavior(
        Guid id,
        UpdateBehaviorDto dto)
    {
        try
        {
            var result = await _breedService.UpdateBehaviorAsync(id, dto);

            if (result is null)
            {
                return NotFound(new { message = "Race introuvable." });
            }

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}/needs-and-education")]
    public async Task<ActionResult<DogBreedDto>> UpdateNeedsAndEducation(
        Guid id,
        UpdateNeedsAndEducationDto dto)
    {
        try
        {
            var result = await _breedService.UpdateNeedsAndEducationAsync(id, dto);

            if (result is null)
            {
                return NotFound(new { message = "Race introuvable." });
            }

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}/living-conditions")]
    public async Task<ActionResult<DogBreedDto>> UpdateLivingConditions(
        Guid id,
        UpdateLivingConditionsDto dto)
    {
        try
        {
            var result = await _breedService.UpdateLivingConditionsAsync(id, dto);

            if (result is null)
            {
                return NotFound(new { message = "Race introuvable." });
            }

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}/health-and-grooming")]
    public async Task<ActionResult<DogBreedDto>> UpdateHealthAndGrooming(
        Guid id,
        UpdateHealthAndGroomingDto dto)
    {
        try
        {
            var result = await _breedService.UpdateHealthAndGroomingAsync(id, dto);

            if (result is null)
            {
                return NotFound(new { message = "Race introuvable." });
            }

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}/adoption-information")]
    public async Task<ActionResult<DogBreedDto>> UpdateAdoptionInformation(
        Guid id,
        UpdateAdoptionInformationDto dto)
    {
        try
        {
            var result = await _breedService.UpdateAdoptionInformationAsync(id, dto);

            if (result is null)
            {
                return NotFound(new { message = "Race introuvable." });
            }

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}/physical-appearance")]
    public async Task<ActionResult<DogBreedDto>> UpdatePhysicalAppearance(
        Guid id,
        UpdatePhysicalAppearanceDto dto)
    {
        try
        {
            var result = await _breedService.UpdatePhysicalAppearanceAsync(id, dto);

            if (result is null)
            {
                return NotFound(new { message = "Race introuvable." });
            }

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}/physical-characteristics")]
    public async Task<ActionResult<DogBreedDto>> UpdatePhysicalCharacteristics(
        Guid id,
        UpdatePhysicalCharacteristicsDto dto)
    {
        try
        {
            var result = await _breedService.UpdatePhysicalCharacteristicsAsync(id, dto);

            if (result is null)
            {
                return NotFound(new { message = "Race introuvable." });
            }

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}/budget")]
    public async Task<ActionResult<DogBreedDto>> UpdateBudget(
        Guid id,
        UpdateBudgetDto dto)
    {
        try
        {
            var result = await _breedService.UpdateBudgetAsync(id, dto);

            if (result is null)
            {
                return NotFound(new { message = "Race introuvable." });
            }

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}/primary-image/{imageId:guid}")]
    public async Task<ActionResult<DogBreedDto>> SetPrimaryImage(
        Guid id,
        Guid imageId)
    {
        try
        {
            var result = await _breedService.SetPrimaryImageAsync(id, imageId);

            if (result is null)
            {
                return NotFound(new { message = "Race introuvable." });
            }

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}/publish")]
    public async Task<ActionResult<DogBreedDto>> Publish(Guid id)
    {
        try
        {
            var result = await _breedService.PublishAsync(id);

            if (result is null)
            {
                return NotFound(new { message = "Race introuvable." });
            }

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}/unpublish")]
    public async Task<ActionResult<DogBreedDto>> Unpublish(Guid id)
    {
        try
        {
            var result = await _breedService.UnpublishAsync(id);

            if (result is null)
            {
                return NotFound(new { message = "Race introuvable." });
            }

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteDogBreed(Guid id)
    {
        try
        {
            bool deleted = await _breedService.DeleteDogBreedAsync(id);

            if (!deleted)
            {
                return NotFound(new { message = "Race introuvable." });
            }

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}