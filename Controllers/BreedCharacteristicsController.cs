using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EthiDog.Api.Services;
using EthiDog.Api.Dtos.BreedCharacteristic;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EthiDog.Api.Controllers;

[ApiController]
[Route("api/breed-characteristics")]
[Authorize(Roles = "Admin")]
[AutoValidateAntiforgeryToken]
public class BreedCharacteristicsController : ControllerBase
{
    private readonly BreedCharacteristicsService _breedCharacteristicsService;

    public BreedCharacteristicsController(
        BreedCharacteristicsService breedCharacteristicsService
    )
    {
        _breedCharacteristicsService = breedCharacteristicsService;
    }

    [HttpPost]
    public async  Task<ActionResult<BreedCharacteristicDto>> Create(
        CreateBreedCharacteristicDto dto)
    {
        try
        {
            var result = await _breedCharacteristicsService.CreateAsync(dto);
            
            return StatusCode(StatusCodes.Status201Created, result);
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

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<BreedCharacteristicDto?>> Update(
        Guid id,
        UpdateBreedCharacteristicDto dto)
    {
        try
        {
            var result = await _breedCharacteristicsService.UpdateAsync(id, dto);

            if (result is null)
            {
                return NotFound(new { message = "Caractéristiques introuvables." });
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

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteCharacteristics(
        Guid id)
    {
        try
        {
            bool deleted = await _breedCharacteristicsService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(new { message = "Caractéristiques introuvables." });
            }

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}