using EthiDog.Api.Data;
using EthiDog.Api.Dtos.Questions;
using EthiDog.Api.Dtos.Reponses;
using Microsoft.EntityFrameworkCore;
using EthiDog.Api.Models;

namespace EthiDog.Api.Services;

public class QuestionService
{
    private readonly AppDbContext _appDbContext;

    public QuestionService(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<List<QuestionDto>> GetAllAsync()
    {
        return await _appDbContext.QuestionnaireQuestions
            .OrderBy(question => question.DisplayOrder)
            .Select(question => new QuestionDto
            {
                Id = question.Id,
                Code = question.Code,
                Text = question.Text,
                Description = question.Description,
                DisplayOrder = question.DisplayOrder,
                IsActive = question.IsActive,
                QuestionType = question.QuestionType,
                Options = question.Options
                    .OrderBy(option => option.DisplayOrder)
                    .Select(option => new QuestionOptionDto
                    {
                        Id = option.Id,
                        QuestionnaireQuestionId = option.QuestionnaireQuestionId,
                        Code = option.Code,
                        Text = option.Text,
                        DisplayOrder = option.DisplayOrder,
                        CreatedAt = option.CreatedAt,
                        UpdatedAt = option.UpdatedAt
                    }).ToList(),
                CreatedAt = question.CreatedAt,
                UpdatedAt = question.UpdatedAt
            })
            .ToListAsync();
    }

    public async Task<QuestionDto?> GetByIdAsync(Guid id)
    {
        return await _appDbContext.QuestionnaireQuestions
            .Where(question => question.Id == id)
            .Select(question => new QuestionDto
            {
                Id = question.Id,
                Code = question.Code,
                Text = question.Text,
                Description = question.Description,
                DisplayOrder = question.DisplayOrder,
                IsActive = question.IsActive,
                QuestionType = question.QuestionType,
                Options = question.Options
                    .OrderBy(option => option.DisplayOrder)
                    .Select(option => new QuestionOptionDto
                    {
                        Id = option.Id,
                        QuestionnaireQuestionId = option.QuestionnaireQuestionId,
                        Code = option.Code,
                        Text = option.Text,
                        DisplayOrder = option.DisplayOrder,
                        CreatedAt = option.CreatedAt,
                        UpdatedAt = option.UpdatedAt
                    }).ToList(),
                CreatedAt = question.CreatedAt,
                UpdatedAt = question.UpdatedAt
            })
            .FirstOrDefaultAsync();
    }

    public async Task<QuestionDto> CreateAsync(
        CreateQuestionDto dto)
    {
        var question = new QuestionnaireQuestion(
            dto.Code,
            dto.Text,
            dto.Description,
            dto.DisplayOrder,
            dto.QuestionType);

        bool codeExists = await _appDbContext.QuestionnaireQuestions
            .AnyAsync(q => q.Code == question.Code);

        if (codeExists)
        {
            throw new InvalidOperationException(
                "Une question avec code existe déjà.");
        }

        bool isDisplayOrderTaken = await _appDbContext.QuestionnaireQuestions
            .AnyAsync(q => q.DisplayOrder == question.DisplayOrder);

        if (isDisplayOrderTaken)
        {
            throw new InvalidOperationException(
                "Impossible d'utilisé un ordre d'affichage déjà prit.");
        }

        _appDbContext.QuestionnaireQuestions.Add(question);

        await _appDbContext.SaveChangesAsync();

        return new QuestionDto
        {
            Id = question.Id,
            Code = question.Code,
            Text = question.Text,
            Description = question.Description,
            DisplayOrder = question.DisplayOrder,
            IsActive = question.IsActive,
            QuestionType = question.QuestionType,
            Options = question.Options.Select(q => new QuestionOptionDto
            {
                Id = q.Id,
                QuestionnaireQuestionId = q.QuestionnaireQuestionId,
                Code = q.Code,
                Text = q.Text,
                DisplayOrder = q.DisplayOrder,
                CreatedAt = q.CreatedAt,
                UpdatedAt = q.UpdatedAt
            }).ToList(),
            CreatedAt = question.CreatedAt,
            UpdatedAt = question.UpdatedAt
        };
    }

    public async Task<QuestionDto?> UpdateAsync(
        Guid id,
        UpdateQuestionDto dto)
    {
        var question = await _appDbContext.QuestionnaireQuestions
            .Include(q => q.Options)
            .FirstOrDefaultAsync(q => q.Id == id);

        if (question is null)
        {
            return null;
        }

        var orderTaken = await _appDbContext.QuestionnaireQuestions
            .AnyAsync(q => q.DisplayOrder == dto.DisplayOrder && q.Id != question.Id);

        if (orderTaken)
        {
            throw new InvalidOperationException(
                "Ce numéro d'ordre de question est déjà prit.");
        }
        
        question.Update(
            dto.Text,
            dto.Description,
            dto.DisplayOrder,
            dto.QuestionType
            );

        await _appDbContext.SaveChangesAsync();
        
        return new QuestionDto
        {
            Id = question.Id,
            Code = question.Code,
            Text = question.Text,
            Description = question.Description,
            DisplayOrder = question.DisplayOrder,
            IsActive = question.IsActive,
            QuestionType = question.QuestionType,
            Options = question.Options
                .OrderBy(q => q.DisplayOrder)
                .Select(q => new QuestionOptionDto
            {
                Id = q.Id,
                QuestionnaireQuestionId = q.QuestionnaireQuestionId,
                Code = q.Code,
                Text = q.Text,
                DisplayOrder = q.DisplayOrder,
                CreatedAt = q.CreatedAt,
                UpdatedAt = q.UpdatedAt
            }).ToList(),
            CreatedAt = question.CreatedAt,
            UpdatedAt = question.UpdatedAt
        };
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var question = await _appDbContext.QuestionnaireQuestions
            .Include(q => q.Options)
            .FirstOrDefaultAsync(q => q.Id == id);

        if (question is null)
        {
            return false;
        }
        
        if (question.Options.Count > 0)
        {
            throw new InvalidOperationException(
                "Impissible de supprimé une Question qui contient encore des réponses.");
        }

        _appDbContext.Remove(question);

        await _appDbContext.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ActivateAsync(Guid id)
    {
        var question = await _appDbContext.QuestionnaireQuestions
            .Include(q => q.Options)
            .FirstOrDefaultAsync(q => q.Id == id);

        if (question is null)
        {
            return false;
        }
        
        question.Activate();

        await _appDbContext.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeactivateAsync(Guid id)
    {
        var question = await _appDbContext.QuestionnaireQuestions
            .FirstOrDefaultAsync(q => q.Id == id);

        if (question is null)
        {
            return false;
        }
        
        question.Deactivate();

        await _appDbContext.SaveChangesAsync();

        return true;
    }
}