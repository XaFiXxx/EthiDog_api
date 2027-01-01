using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EthiDog.Api.Services;
using EthiDog.Api.Dtos.Questions;

namespace EthiDog.Api.Controllers;

[ApiController]
[Route("api/questions")]
[Authorize(Roles = "Admin")]
[AutoValidateAntiforgeryToken]

public class QuestionController : ControllerBase
{
    private readonly QuestionService _questionService;

    public QuestionController(QuestionService questionService)
    {
        _questionService = questionService;
    }

    [HttpGet]
    public async Task<ActionResult<List<QuestionDto>>> GetAll()
    {
        var result = await _questionService.GetAllAsync();

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<QuestionDto>> GetById(Guid id)
    {
        var result = await _questionService.GetByIdAsync(id);

        if (result == null)
        {
            return NotFound(new {message = "Cette question n'existe pas."});
        }

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<QuestionDto>> Create(
        CreateQuestionDto dto)
    {
        try
        {
            var result = await _questionService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id },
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
    public async Task<ActionResult<QuestionDto>> Update(
        Guid id,
        UpdateQuestionDto dto)
    {
        try
        {
            var result = await _questionService.UpdateAsync(id, dto);

            if (result == null)
            {
                return NotFound(new {message = "Cette question n'existe pas."});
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
            var result = await _questionService.DeleteAsync(id);
            
            if (!result)
            {
                return NotFound(new {message = "Cette question n'existe pas."});
            }

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id)
    {
        try
        {
            var result = await _questionService.ActivateAsync(id);
            
            if (!result)
            {
                return NotFound(new {message = "Cette question n'existe pas."});
            }

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
    
    [HttpPut("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id)
    {
        try
        {
            var result = await _questionService.DeactivateAsync(id);
            
            if (!result)
            {
                return NotFound(new {message = "Cette question n'existe pas."});
            }

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}