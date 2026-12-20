using System.Linq.Expressions;
using DigitalMarketingAgency.BLL.Common;
using DigitalMarketingAgency.BLL.DTOs;
using DigitalMarketingAgency.BLL.Interfaces;
using DigitalMarketingAgency.DAL.Data;
using DigitalMarketingAgency.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace DigitalMarketingAgency.BLL.Services;

public class ClientService : IClientService
{
    private readonly ApplicationDbContext _db;

    public ClientService(ApplicationDbContext db) => _db = db;

    internal static readonly Expression<Func<Client, ClientDto>> Map = c => new ClientDto
    {
        Id = c.Id,
        FullName = c.FullName,
        Email = c.Email,
        Phone = c.Phone,
        CompanyName = c.CompanyName,
        Address = c.Address,
        CreatedAt = c.CreatedAt,
        CampaignCount = c.Campaigns.Count
    };

    public async Task<List<ClientDto>> GetAllAsync(string? search = null)
    {
        var query = _db.Clients.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(c => c.FullName.Contains(term)
                                     || c.Email.Contains(term)
                                     || (c.CompanyName != null && c.CompanyName.Contains(term)));
        }
        return await query.OrderBy(c => c.FullName).Select(Map).ToListAsync();
    }

    public Task<ClientDto?> GetByIdAsync(int id)
        => _db.Clients.AsNoTracking().Where(c => c.Id == id).Select(Map).FirstOrDefaultAsync();

    public async Task<OperationResult> CreateAsync(ClientDto dto)
    {
        var errors = Validate(dto);
        if (errors.Count > 0) return OperationResult.Fail(errors);

        _db.Clients.Add(new Client
        {
            FullName = dto.FullName.Trim(),
            Email = dto.Email.Trim(),
            Phone = dto.Phone.NullIfEmpty(),
            CompanyName = dto.CompanyName.NullIfEmpty(),
            Address = dto.Address.NullIfEmpty(),
            CreatedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    public async Task<OperationResult> UpdateAsync(ClientDto dto)
    {
        var entity = await _db.Clients.FindAsync(dto.Id);
        if (entity == null) return OperationResult.Fail("The client does not exist.");

        var errors = Validate(dto);
        if (errors.Count > 0) return OperationResult.Fail(errors);

        entity.FullName = dto.FullName.Trim();
        entity.Email = dto.Email.Trim();
        entity.Phone = dto.Phone.NullIfEmpty();
        entity.CompanyName = dto.CompanyName.NullIfEmpty();
        entity.Address = dto.Address.NullIfEmpty();
        await _db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        var entity = await _db.Clients.FindAsync(id);
        if (entity == null) return OperationResult.Fail("The client does not exist.");

        var campaignCount = await _db.Campaigns.CountAsync(p => p.ClientId == id);
        if (campaignCount > 0)
            return OperationResult.Fail($"This client has {campaignCount} campaign(s) and cannot be deleted. Delete or reassign the campaigns first.");

        _db.Clients.Remove(entity);
        await _db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    private static List<string> Validate(ClientDto dto)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(dto.FullName)) errors.Add("Full name is required.");
        if (string.IsNullOrWhiteSpace(dto.Email)) errors.Add("Email is required.");
        return errors;
    }
}
