using DigitalMarketingAgency.BLL.DTOs;
using DigitalMarketingAgency.BLL.Interfaces;
using DigitalMarketingAgency.DAL.Data;
using DigitalMarketingAgency.DAL.Enums;
using Microsoft.EntityFrameworkCore;

namespace DigitalMarketingAgency.BLL.Services;

public class DashboardService : IDashboardService
{
    private readonly ApplicationDbContext _db;

    public DashboardService(ApplicationDbContext db) => _db = db;

    public async Task<DashboardDto> GetAsync()
    {
        var today = DateTime.Today;

        var dto = new DashboardDto
        {
            TotalClients = await _db.Clients.CountAsync(),
            TotalCampaigns = await _db.Campaigns.CountAsync(),
            ActiveCampaigns = await _db.Campaigns.CountAsync(p => p.Status == CampaignStatus.InProgress),
            CompletedCampaigns = await _db.Campaigns.CountAsync(p => p.Status == CampaignStatus.Completed),
            TotalSpecialists = await _db.Specialists.CountAsync(),
            OutstandingInvoices = await _db.Invoices.CountAsync(i => i.Status != InvoiceStatus.Paid),
            OutstandingAmount = await _db.Invoices
                .Where(i => i.Status != InvoiceStatus.Paid)
                .SumAsync(i => (decimal?)i.Amount) ?? 0m,
            OverdueInvoices = await _db.Invoices.CountAsync(i =>
                i.Status == InvoiceStatus.Overdue || (i.Status == InvoiceStatus.Unpaid && i.DueDate < today))
        };

        dto.RecentCampaigns = await _db.Campaigns.AsNoTracking()
            .OrderByDescending(p => p.CreatedAt)
            .Take(6)
            .Select(CampaignService.Map)
            .ToListAsync();

        return dto;
    }
}
