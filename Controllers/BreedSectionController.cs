using EthiDog.Api.Services;
using EthiDog.Api.Dtos.BreedSection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EthiDog.Api.Controllers;

[ApiController]
[Route("api/breed-sections")]
[Authorize(Roles = "Admin")]
[AutoValidateAntiforgeryToken]
public class BreedSectionController : ControllerBase
{
    private readonly BreedSectionService _breedSectionService;

    public BreedSectionController(BreedSectionService breedSectionService)
    {
        _breedSectionService = breedSectionService;
    }

    [HttpGet]
    public async Task<ActionResult<List<BreedSectionDto>>> GetAll()
    {
        var result = await _breedSectionService.GetAllAsync();

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BreedSectionDto>> GetById(Guid id)
    {
        var result = await _breedSectionService.GetByIdAsync(id);

        if (result == null)
        {
            return NotFound(new
            {
                message = "Section introuvable."
            });
        }

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<BreedSectionDto>> Create(CreateBreedSectionDto dto)
    {
        try
        {
            var result = await _breedSectionService.CreateBreedSectionAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new {id = result.Id},
                result
            );
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<BreedSectionDto>> Update(
        Guid id,
        UpdateBreedSectionDto dto)
    {
        try
        {
            var result = await _breedSectionService.UpdateBreedSectionAsync(id, dto);

            if (result == null)
            {
                return NotFound(new
                {
                    message = "Section introuvable."
                });
            }

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            bool deleted = await _breedSectionService.DeleteSectionAsync(id);

            if (!deleted)
            {
                return NotFound(new
                {
                    message = "Section introuvable."
                });
            }

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}