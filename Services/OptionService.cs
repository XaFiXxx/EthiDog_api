using EthiDog.Api.Data;
using EthiDog.Api.Models;
using EthiDog.Api.Dtos.Reponses;
using Microsoft.EntityFrameworkCore;

namespace EthiDog.Api.Services;

public class OptionService
{
    private readonly AppDbContext _appDbContext;

    public OptionService(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<QuestionOptionDto> CreateAsync(
        CreateQuestionOptionDto dto)
    {
        var option = new QuestionnaireOption(
            dto.QuestionnaireQuestionId,
            dto.Code,
            dto.Text,
            dto.DisplayOrder);

        bool questionExists = await _appDbContext.QuestionnaireQuestions
            .AnyAsync(q => q.Id == option.QuestionnaireQuestionId);

        if (!questionExists)
        {
            throw new ArgumentException(
                "La question associée n'existe pas.");
        }

        bool codeExists = await _appDbContext.QuestionnaireOptions
            .AnyAsync(o => o.Code == option.Code
                && o.QuestionnaireQuestionId == option.QuestionnaireQuestionId);

        if (codeExists)
        {
            throw new InvalidOperationException(
                "Ce code est déjà utilisé pour cette question.");
        }

        bool orderTaken = await _appDbContext.QuestionnaireOptions
            .AnyAsync(o => o.DisplayOrder == option.DisplayOrder
                && o.QuestionnaireQuestionId == option.QuestionnaireQuestionId);

        if (orderTaken)
        {
            throw new InvalidOperationException(
                "Cet ordre d'affichage est déjà utilisé pour cette question.");
        }

        _appDbContext.QuestionnaireOptions.Add(option);

        await _appDbContext.SaveChangesAsync();

        return new QuestionOptionDto
        {
            Id = option.Id,
            QuestionnaireQuestionId = option.QuestionnaireQuestionId,
            Code = option.Code,
            Text = option.Text,
            DisplayOrder = option.DisplayOrder,
            CreatedAt = option.CreatedAt,
            UpdatedAt = option.UpdatedAt
        };
    }

    public async Task<QuestionOptionDto?> UpdateAsync(
        Guid id,
        UpdateQuestionOptionDto dto)
    {
        var option = await _appDbContext.QuestionnaireOptions
            .FirstOrDefaultAsync(o => o.Id == id);

        if (option is null)
        {
            return null;
        }

        bool orderTaken = await _appDbContext.QuestionnaireOptions
            .AnyAsync(o => o.DisplayOrder == dto.DisplayOrder
                && o.QuestionnaireQuestionId == option.QuestionnaireQuestionId
                && o.Id != option.Id);

        if (orderTaken)
        {
            throw new InvalidOperationException(
                "Cet ordre d'affichage est déjà utilisé pour cette question.");
        }

        option.Update(
            dto.Text,
            dto.DisplayOrder);

        await _appDbContext.SaveChangesAsync();

        return new QuestionOptionDto
        {
            Id = option.Id,
            QuestionnaireQuestionId = option.QuestionnaireQuestionId,
            Code = option.Code,
            Text = option.Text,
            DisplayOrder = option.DisplayOrder,
            CreatedAt = option.CreatedAt,
            UpdatedAt = option.UpdatedAt
        };
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var option = await _appDbContext.QuestionnaireOptions
            .Include(o => o.QuestionnaireQuestion)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (option is null)
        {
            return false;
        }

        if (option.QuestionnaireQuestion.IsActive)
        {
            int optionCount = await _appDbContext.QuestionnaireOptions
                .CountAsync(o =>
                    o.QuestionnaireQuestionId == option.QuestionnaireQuestionId);

            if (optionCount <= 2)
            {
                throw new InvalidOperationException(
                    "Une question active doit posséder au moins deux réponses.");
            }
        }

        _appDbContext.QuestionnaireOptions.Remove(option);

        await _appDbContext.SaveChangesAsync();

        return true;
    }
}