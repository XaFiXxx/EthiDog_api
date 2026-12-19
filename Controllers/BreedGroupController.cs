using EthiDog.Api.Services;
using EthiDog.Api.Dtos.BreedGroup;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace EthiDog.Api.Controllers;

[ApiController]
[Route("api/breed-groups")]
[Authorize(Roles = "Admin")]
[AutoValidateAntiforgeryToken]
public class BreedGroupController : ControllerBase
{
    private readonly BreedGroupService _breedGroupService;

    public BreedGroupController(BreedGroupService breedGroupService)
    {
        _breedGroupService = breedGroupService;
    }

    [HttpGet]
    public async Task<ActionResult<List<BreedGroupDto>>> GetAll()
    {
        var result = await _breedGroupService.GetAllAsync();

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BreedGroupDto>> GetById(Guid id)
    {
        var result = await _breedGroupService.GetByIdAsync(id);

        if (result == null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpGet("{slug}")]
    public async Task<ActionResult<BreedGroupDto>> GetBySlug(string slug)
    {
        var result = await _breedGroupService.GetBySlugAsync(slug);

        if (result == null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<BreedGroupDto>> Create(
        CreateBreedGroupDto dto)
    {
        try
        {
            var result = await _breedGroupService
                .CreateBreedGroupAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id },
                result
            );
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<BreedGroupDto>> Update(
        Guid id,
        UpdateBreedGroupDto dto)
    {
        try
        {
            var result = await _breedGroupService
                .UpdateBreedGroupAsync(id, dto);

            if (result == null)
            {
                return NotFound();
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
            bool deleted = await _breedGroupService
                .DeleteBreedGroupAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}