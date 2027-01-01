using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EthiDog.Api.Services;
using EthiDog.Api.Dtos.Reponses;

namespace EthiDog.Api.Controllers;

[ApiController]
[Route("api/question-options")]
[Authorize(Roles = "Admin")]
[AutoValidateAntiforgeryToken]
public class OptionController : ControllerBase
{
    private readonly OptionService _optionService;

    public OptionController(OptionService optionService)
    {
        _optionService = optionService;
    }

    [HttpPost]
    public async Task<ActionResult<QuestionOptionDto>> Create(
        CreateQuestionOptionDto dto)
    {
        try
        {
            var result = await _optionService.CreateAsync(dto);

            return StatusCode(
                StatusCodes.Status201Created,
                result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<QuestionOptionDto>> Update(
        Guid id,
        UpdateQuestionOptionDto dto)
    {
        try
        {
            var result = await _optionService.UpdateAsync(id, dto);

            if (result is null)
            {
                return NotFound(new
                {
                    message = "Cette option n'existe pas."
                });
            }

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            bool deleted = await _optionService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(new
                {
                    message = "Cette option n'existe pas."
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