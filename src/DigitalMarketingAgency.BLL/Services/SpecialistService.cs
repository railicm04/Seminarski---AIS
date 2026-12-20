using DigitalMarketingAgency.BLL.Common;
using DigitalMarketingAgency.BLL.DTOs;
using DigitalMarketingAgency.BLL.Interfaces;
using DigitalMarketingAgency.DAL.Data;
using DigitalMarketingAgency.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace DigitalMarketingAgency.BLL.Services;

public class SpecialistService : ISpecialistService
{
    private readonly ApplicationDbContext _db;

    public SpecialistService(ApplicationDbContext db) => _db = db;

    private static IQueryable<SpecialistDto> Campaign(IQueryable<Specialist> query) =>
        query.Select(d => new SpecialistDto
        {
            Id = d.Id,
            FullName = d.FullName,
            Email = d.Email,
            Phone = d.Phone,
            Specialization = d.Specialization,
            IsActive = d.IsActive,
            HasAccount = d.ApplicationUserId != null
        });

    public async Task<List<SpecialistDto>> GetAllAsync(string? search = null)
    {
        var query = _db.Specialists.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(d => d.FullName.Contains(term)
                                     || d.Email.Contains(term)
                                     || (d.Specialization != null && d.Specialization.Contains(term)));
        }
        return await Campaign(query.OrderBy(d => d.FullName)).ToListAsync();
    }

    public Task<SpecialistDto?> GetByIdAsync(int id)
        => Campaign(_db.Specialists.AsNoTracking().Where(d => d.Id == id)).FirstOrDefaultAsync();

    public async Task<OperationResult> CreateAsync(SpecialistDto dto)
    {
        var errors = await ValidateAsync(dto);
        if (errors.Count > 0) return OperationResult.Fail(errors);

        _db.Specialists.Add(new Specialist
        {
            FullName = dto.FullName.Trim(),
            Email = dto.Email.Trim(),
            Phone = dto.Phone.NullIfEmpty(),
            Specialization = dto.Specialization.NullIfEmpty(),
            IsActive = dto.IsActive
        });
        await _db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    public async Task<OperationResult> UpdateAsync(SpecialistDto dto)
    {
        var entity = await _db.Specialists.FindAsync(dto.Id);
        if (entity == null) return OperationResult.Fail("The specialist does not exist.");

        var errors = await ValidateAsync(dto);
        if (errors.Count > 0) return OperationResult.Fail(errors);

        entity.FullName = dto.FullName.Trim();
        entity.Email = dto.Email.Trim();
        entity.Phone = dto.Phone.NullIfEmpty();
        entity.Specialization = dto.Specialization.NullIfEmpty();
        entity.IsActive = dto.IsActive;
        await _db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        var entity = await _db.Specialists.FindAsync(id);
        if (entity == null) return OperationResult.Fail("The specialist does not exist.");

        var campaigns = await _db.Campaigns.CountAsync(p => p.SpecialistId == id);
        var tasks = await _db.Tasks.CountAsync(t => t.AssignedSpecialistId == id);
        if (campaigns > 0 || tasks > 0)
            return OperationResult.Fail($"This specialist is assigned to {campaigns} campaign(s) and {tasks} task(s). Reassign them first, or mark the specialist as inactive instead.");

        _db.Specialists.Remove(entity);
        await _db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    private async Task<List<string>> ValidateAsync(SpecialistDto dto)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(dto.FullName)) errors.Add("Full name is required.");
        if (string.IsNullOrWhiteSpace(dto.Email))
        {
            errors.Add("Email is required.");
        }
        else
        {
            var email = dto.Email.Trim();
            if (await _db.Specialists.AnyAsync(d => d.Email == email && d.Id != dto.Id))
                errors.Add("A specialist with this email already exists.");
        }
        return errors;
    }
}
