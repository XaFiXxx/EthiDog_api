using EthiDog.Api.Services;
using EthiDog.Api.Dtos.BreedImage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EthiDog.Api.Controllers;

[ApiController]
[Route("api/breed-images")]
[Authorize(Roles = "Admin")]
[AutoValidateAntiforgeryToken]
public class BreedImageController : ControllerBase
{
    private readonly BreedImageService _breedImageService;

    public BreedImageController(BreedImageService breedImageService)
    {
        _breedImageService = breedImageService;
    }

    [HttpPost]
    public async Task<ActionResult<BreedImageDto>> Create([FromForm] CreateBreedImageDto dto)
    {
        try
        {
            var result = await _breedImageService.UploadAsync(dto);
            
            return StatusCode(StatusCodes.Status201Created, result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<BreedImageDto>> Update(
        Guid id,
        [FromForm] UpdateBreedImageDto dto)
    {
        try
        {
            var result = await _breedImageService.UpdateAsync(id, dto);

            if (result is null)
            {
                return NotFound(new { message = "Image introuvable." });
            }

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteBreedImage(Guid id)
    {
        try
        {
            bool deleted = await _breedImageService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(new { message = "Image introuvable." });
            }

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}