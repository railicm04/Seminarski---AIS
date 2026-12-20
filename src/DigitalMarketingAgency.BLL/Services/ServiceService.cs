using DigitalMarketingAgency.BLL.Common;
using DigitalMarketingAgency.BLL.DTOs;
using DigitalMarketingAgency.BLL.Interfaces;
using DigitalMarketingAgency.DAL.Data;
using DigitalMarketingAgency.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace DigitalMarketingAgency.BLL.Services;

public class ServiceService : IServiceService
{
    private readonly ApplicationDbContext _db;

    public ServiceService(ApplicationDbContext db) => _db = db;

    private static IQueryable<ServiceDto> Campaign(IQueryable<Service> query) =>
        query.Select(s => new ServiceDto
        {
            Id = s.Id,
            Name = s.Name,
            Description = s.Description,
            BasePrice = s.BasePrice,
            IsActive = s.IsActive
        });

    public async Task<List<ServiceDto>> GetAllAsync(string? search = null)
    {
        var query = _db.Services.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(s => s.Name.Contains(term) || (s.Description != null && s.Description.Contains(term)));
        }
        return await Campaign(query.OrderBy(s => s.Name)).ToListAsync();
    }

    public Task<ServiceDto?> GetByIdAsync(int id)
        => Campaign(_db.Services.AsNoTracking().Where(s => s.Id == id)).FirstOrDefaultAsync();

    public async Task<OperationResult> CreateAsync(ServiceDto dto)
    {
        var errors = Validate(dto);
        if (errors.Count > 0) return OperationResult.Fail(errors);

        _db.Services.Add(new Service
        {
            Name = dto.Name.Trim(),
            Description = dto.Description.NullIfEmpty(),
            BasePrice = dto.BasePrice,
            IsActive = dto.IsActive
        });
        await _db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    public async Task<OperationResult> UpdateAsync(ServiceDto dto)
    {
        var entity = await _db.Services.FindAsync(dto.Id);
        if (entity == null) return OperationResult.Fail("The service does not exist.");

        var errors = Validate(dto);
        if (errors.Count > 0) return OperationResult.Fail(errors);

        entity.Name = dto.Name.Trim();
        entity.Description = dto.Description.NullIfEmpty();
        entity.BasePrice = dto.BasePrice;
        entity.IsActive = dto.IsActive;
        await _db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        var entity = await _db.Services.FindAsync(id);
        if (entity == null) return OperationResult.Fail("The service does not exist.");

        var campaigns = await _db.Campaigns.CountAsync(p => p.ServiceId == id);
        if (campaigns > 0)
            return OperationResult.Fail($"This service is used by {campaigns} campaign(s) and cannot be deleted. Mark it as inactive instead.");

        _db.Services.Remove(entity);
        await _db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    private static List<string> Validate(ServiceDto dto)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(dto.Name)) errors.Add("Service name is required.");
        if (dto.BasePrice < 0) errors.Add("Base price cannot be negative.");
        return errors;
    }
}
