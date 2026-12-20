using DigitalMarketingAgency.BLL.DTOs;
using DigitalMarketingAgency.BLL.Interfaces;
using DigitalMarketingAgency.DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace DigitalMarketingAgency.BLL.Services;

public class LookupService : ILookupService
{
    private readonly ApplicationDbContext _db;

    public LookupService(ApplicationDbContext db) => _db = db;

    public Task<List<LookupDto>> GetClientsAsync()
        => _db.Clients.AsNoTracking()
            .OrderBy(c => c.FullName)
            .Select(c => new LookupDto
            {
                Id = c.Id,
                Name = c.CompanyName != null ? c.FullName + " (" + c.CompanyName + ")" : c.FullName
            })
            .ToListAsync();

    public Task<List<LookupDto>> GetServicesAsync(int? includeId = null)
        => _db.Services.AsNoTracking()
            .Where(s => s.IsActive || s.Id == includeId)
            .OrderBy(s => s.Name)
            .Select(s => new LookupDto { Id = s.Id, Name = s.Name })
            .ToListAsync();

    public Task<List<LookupDto>> GetSpecialistsAsync(int? includeId = null)
        => _db.Specialists.AsNoTracking()
            .Where(d => d.IsActive || d.Id == includeId)
            .OrderBy(d => d.FullName)
            .Select(d => new LookupDto { Id = d.Id, Name = d.FullName })
            .ToListAsync();

    public Task<List<LookupDto>> GetCampaignsAsync()
        => _db.Campaigns.AsNoTracking()
            .OrderBy(p => p.Name)
            .Select(p => new LookupDto { Id = p.Id, Name = p.Name + " - " + p.Client.FullName })
            .ToListAsync();
}
