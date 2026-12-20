using System.Linq.Expressions;
using DigitalMarketingAgency.BLL.Common;
using DigitalMarketingAgency.BLL.DTOs;
using DigitalMarketingAgency.BLL.Interfaces;
using DigitalMarketingAgency.DAL.Data;
using DigitalMarketingAgency.DAL.Entities;
using DigitalMarketingAgency.DAL.Enums;
using Microsoft.EntityFrameworkCore;

namespace DigitalMarketingAgency.BLL.Services;

public class TaskService : ITaskService
{
    private readonly ApplicationDbContext _db;

    public TaskService(ApplicationDbContext db) => _db = db;

    internal static readonly Expression<Func<MarketingTask, TaskDto>> Map = t => new TaskDto
    {
        Id = t.Id,
        Title = t.Title,
        Description = t.Description,
        CampaignId = t.CampaignId,
        CampaignName = t.Campaign.Name,
        AssignedSpecialistId = t.AssignedSpecialistId,
        AssignedSpecialistName = t.AssignedSpecialist != null ? t.AssignedSpecialist.FullName : null,
        DueDate = t.DueDate,
        Status = t.Status,
        Priority = t.Priority
    };

    public async Task<List<TaskDto>> GetAllAsync(string? search = null, MarketingTaskStatus? status = null)
    {
        var query = _db.Tasks.AsNoTracking().AsQueryable();
        if (status.HasValue) query = query.Where(t => t.Status == status.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(t => t.Title.Contains(term)
                                     || t.Campaign.Name.Contains(term)
                                     || (t.AssignedSpecialist != null && t.AssignedSpecialist.FullName.Contains(term)));
        }
        return await query.OrderBy(t => t.DueDate).Select(Map).ToListAsync();
    }

    public Task<List<TaskDto>> GetForSpecialistAsync(string userId)
        => _db.Tasks.AsNoTracking()
            .Where(t => t.AssignedSpecialist != null && t.AssignedSpecialist.ApplicationUserId == userId)
            .OrderBy(t => t.DueDate)
            .Select(Map)
            .ToListAsync();

    public Task<TaskDto?> GetByIdAsync(int id)
        => _db.Tasks.AsNoTracking().Where(t => t.Id == id).Select(Map).FirstOrDefaultAsync();

    public async Task<OperationResult> CreateAsync(TaskDto dto)
    {
        var errors = await ValidateAsync(dto, existing: null);
        if (errors.Count > 0) return OperationResult.Fail(errors);

        _db.Tasks.Add(new MarketingTask
        {
            Title = dto.Title.Trim(),
            Description = dto.Description.NullIfEmpty(),
            CampaignId = dto.CampaignId,
            AssignedSpecialistId = dto.AssignedSpecialistId,
            DueDate = dto.DueDate.Date,
            Status = dto.Status,
            Priority = dto.Priority
        });
        await _db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    public async Task<OperationResult> UpdateAsync(TaskDto dto)
    {
        var entity = await _db.Tasks.FindAsync(dto.Id);
        if (entity == null) return OperationResult.Fail("The task does not exist.");

        var errors = await ValidateAsync(dto, entity);
        if (errors.Count > 0) return OperationResult.Fail(errors);

        entity.Title = dto.Title.Trim();
        entity.Description = dto.Description.NullIfEmpty();
        entity.CampaignId = dto.CampaignId;
        entity.AssignedSpecialistId = dto.AssignedSpecialistId;
        entity.DueDate = dto.DueDate.Date;
        entity.Status = dto.Status;
        entity.Priority = dto.Priority;
        await _db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        var entity = await _db.Tasks.FindAsync(id);
        if (entity == null) return OperationResult.Fail("The task does not exist.");

        _db.Tasks.Remove(entity);
        await _db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    public async Task<OperationResult> UpdateStatusForSpecialistAsync(int taskId, string userId, MarketingTaskStatus status)
    {
        if (!Enum.IsDefined(status)) return OperationResult.Fail("Invalid task status.");

        var entity = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == taskId
            && t.AssignedSpecialist != null
            && t.AssignedSpecialist.ApplicationUserId == userId);

        // Same message for "missing" and "not yours" so that task ids cannot be probed.
        if (entity == null) return OperationResult.Fail("The task was not found or is not assigned to you.");

        entity.Status = status;
        await _db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    /// <summary>Business rules 5-7 and 11 for tasks.</summary>
    private async Task<List<string>> ValidateAsync(TaskDto dto, MarketingTask? existing)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(dto.Title)) errors.Add("Task title is required.");

        // Rule 5: a task must belong to an existing campaign.
        if (!await _db.Campaigns.AnyAsync(p => p.Id == dto.CampaignId))
            errors.Add("The selected campaign does not exist.");

        // Rule 6: tasks can only be assigned to active specialists.
        if (dto.AssignedSpecialistId.HasValue)
        {
            var specialist = await _db.Specialists.AsNoTracking().FirstOrDefaultAsync(d => d.Id == dto.AssignedSpecialistId.Value);
            if (specialist == null)
                errors.Add("The selected specialist does not exist.");
            else if (!specialist.IsActive && (existing == null || existing.AssignedSpecialistId != dto.AssignedSpecialistId))
                errors.Add("Tasks can only be assigned to active specialists.");
        }

        // Rule 7: a task cannot be completed without an assigned specialist.
        if (dto.Status == MarketingTaskStatus.Completed && !dto.AssignedSpecialistId.HasValue)
            errors.Add("A task cannot be marked as completed without an assigned specialist.");

        // Rule 11: valid status.
        if (!Enum.IsDefined(dto.Status)) errors.Add("Invalid task status.");
        if (!Enum.IsDefined(dto.Priority)) errors.Add("Invalid task priority.");

        return errors;
    }
}
