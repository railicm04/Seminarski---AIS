using System.Linq.Expressions;
using DigitalMarketingAgency.BLL.Common;
using DigitalMarketingAgency.BLL.DTOs;
using DigitalMarketingAgency.BLL.Interfaces;
using DigitalMarketingAgency.DAL.Data;
using DigitalMarketingAgency.DAL.Entities;
using DigitalMarketingAgency.DAL.Enums;
using Microsoft.EntityFrameworkCore;

namespace DigitalMarketingAgency.BLL.Services;

public class CampaignService : ICampaignService
{
    private readonly ApplicationDbContext _db;

    public CampaignService(ApplicationDbContext db) => _db = db;

    internal static readonly Expression<Func<Campaign, CampaignDto>> Map = p => new CampaignDto
    {
        Id = p.Id,
        Name = p.Name,
        Description = p.Description,
        ClientId = p.ClientId,
        ClientName = p.Client.FullName,
        SpecialistId = p.SpecialistId,
        SpecialistName = p.Specialist != null ? p.Specialist.FullName : null,
        ServiceId = p.ServiceId,
        ServiceName = p.Service.Name,
        StartDate = p.StartDate,
        Deadline = p.Deadline,
        Budget = p.Budget,
        Status = p.Status,
        CreatedAt = p.CreatedAt
    };

    public async Task<List<CampaignDto>> GetAllAsync(string? search = null, CampaignStatus? status = null)
    {
        var query = _db.Campaigns.AsNoTracking().AsQueryable();
        if (status.HasValue) query = query.Where(p => p.Status == status.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.Name.Contains(term)
                                     || p.Client.FullName.Contains(term)
                                     || (p.Specialist != null && p.Specialist.FullName.Contains(term)));
        }
        return await query.OrderByDescending(p => p.CreatedAt).Select(Map).ToListAsync();
    }

    public Task<CampaignDto?> GetByIdAsync(int id)
        => _db.Campaigns.AsNoTracking().Where(p => p.Id == id).Select(Map).FirstOrDefaultAsync();

    public async Task<CampaignDetailsDto?> GetDetailsAsync(int id)
    {
        var campaign = await GetByIdAsync(id);
        if (campaign == null) return null;
        return await BuildDetailsAsync(campaign, forUserId: null);
    }

    public Task<List<CampaignDto>> GetForSpecialistAsync(string userId)
        => _db.Campaigns.AsNoTracking()
            .Where(p => (p.Specialist != null && p.Specialist.ApplicationUserId == userId)
                        || p.Tasks.Any(t => t.AssignedSpecialist != null && t.AssignedSpecialist.ApplicationUserId == userId))
            .OrderBy(p => p.Deadline)
            .Select(Map)
            .ToListAsync();

    public async Task<CampaignDetailsDto?> GetDetailsForSpecialistAsync(int campaignId, string userId)
    {
        var campaign = await _db.Campaigns.AsNoTracking()
            .Where(p => p.Id == campaignId
                        && ((p.Specialist != null && p.Specialist.ApplicationUserId == userId)
                            || p.Tasks.Any(t => t.AssignedSpecialist != null && t.AssignedSpecialist.ApplicationUserId == userId)))
            .Select(Map)
            .FirstOrDefaultAsync();

        if (campaign == null) return null;
        return await BuildDetailsAsync(campaign, forUserId: userId);
    }

    private async Task<CampaignDetailsDto> BuildDetailsAsync(CampaignDto campaign, string? forUserId)
    {
        var details = new CampaignDetailsDto
        {
            Campaign = campaign,
            Client = await _db.Clients.AsNoTracking().Where(c => c.Id == campaign.ClientId).Select(ClientService.Map).FirstOrDefaultAsync()
        };

        var tasks = _db.Tasks.AsNoTracking().Where(t => t.CampaignId == campaign.Id);
        if (forUserId != null)
            tasks = tasks.Where(t => t.AssignedSpecialist != null && t.AssignedSpecialist.ApplicationUserId == forUserId);
        details.Tasks = await tasks.OrderBy(t => t.DueDate).Select(TaskService.Map).ToListAsync();

        // Specialists do not see financial documents.
        if (forUserId == null)
        {
            details.Invoices = await _db.Invoices.AsNoTracking()
                .Where(i => i.CampaignId == campaign.Id)
                .OrderByDescending(i => i.IssueDate)
                .Select(InvoiceService.Map)
                .ToListAsync();
        }
        return details;
    }

    public async Task<OperationResult> CreateAsync(CampaignDto dto)
    {
        var errors = await ValidateAsync(dto, existing: null);
        if (errors.Count > 0) return OperationResult.Fail(errors);

        _db.Campaigns.Add(new Campaign
        {
            Name = dto.Name.Trim(),
            Description = dto.Description.NullIfEmpty(),
            ClientId = dto.ClientId,
            SpecialistId = dto.SpecialistId,
            ServiceId = dto.ServiceId,
            StartDate = dto.StartDate.Date,
            Deadline = dto.Deadline.Date,
            Budget = dto.Budget,
            Status = dto.Status,
            CreatedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    public async Task<OperationResult> UpdateAsync(CampaignDto dto)
    {
        var entity = await _db.Campaigns.FindAsync(dto.Id);
        if (entity == null) return OperationResult.Fail("The campaign does not exist.");

        var errors = await ValidateAsync(dto, entity);
        if (errors.Count > 0) return OperationResult.Fail(errors);

        entity.Name = dto.Name.Trim();
        entity.Description = dto.Description.NullIfEmpty();
        entity.ClientId = dto.ClientId;
        entity.SpecialistId = dto.SpecialistId;
        entity.ServiceId = dto.ServiceId;
        entity.StartDate = dto.StartDate.Date;
        entity.Deadline = dto.Deadline.Date;
        entity.Budget = dto.Budget;
        entity.Status = dto.Status;
        await _db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        var entity = await _db.Campaigns.FindAsync(id);
        if (entity == null) return OperationResult.Fail("The campaign does not exist.");

        var invoices = await _db.Invoices.CountAsync(i => i.CampaignId == id);
        if (invoices > 0)
            return OperationResult.Fail($"This campaign has {invoices} invoice(s) and cannot be deleted. Delete the invoices first (or set the campaign status to Cancelled).");

        // Tasks of the campaign are removed by the cascade delete configured in the DAL.
        _db.Campaigns.Remove(entity);
        await _db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    /// <summary>Business rules 1-4 and 10 for campaigns.</summary>
    private async Task<List<string>> ValidateAsync(CampaignDto dto, Campaign? existing)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(dto.Name)) errors.Add("Campaign name is required.");

        // Rule 1: a campaign must belong to an existing client.
        if (!await _db.Clients.AnyAsync(c => c.Id == dto.ClientId))
            errors.Add("The selected client does not exist.");

        // Rule 2: a campaign must have a valid service.
        var service = await _db.Services.AsNoTracking().FirstOrDefaultAsync(s => s.Id == dto.ServiceId);
        if (service == null)
            errors.Add("The selected service does not exist.");
        else if (!service.IsActive && (existing == null || existing.ServiceId != dto.ServiceId))
            errors.Add("The selected service is not active.");

        // Rule 3: a campaign can only be assigned to an (existing) active specialist.
        if (dto.SpecialistId.HasValue)
        {
            var specialist = await _db.Specialists.AsNoTracking().FirstOrDefaultAsync(d => d.Id == dto.SpecialistId.Value);
            if (specialist == null)
                errors.Add("The selected specialist does not exist.");
            else if (!specialist.IsActive && (existing == null || existing.SpecialistId != dto.SpecialistId))
                errors.Add("Campaigns can only be assigned to active specialists.");
        }

        // Rule 4: deadline cannot be earlier than the start date.
        if (dto.Deadline.Date < dto.StartDate.Date)
            errors.Add("The deadline cannot be earlier than the start date.");

        if (dto.Budget < 0) errors.Add("Budget cannot be negative.");

        // Rule 10: valid status.
        if (!Enum.IsDefined(dto.Status)) errors.Add("Invalid campaign status.");

        return errors;
    }
}
