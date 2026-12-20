using System.Linq.Expressions;
using DigitalMarketingAgency.BLL.Common;
using DigitalMarketingAgency.BLL.DTOs;
using DigitalMarketingAgency.BLL.Interfaces;
using DigitalMarketingAgency.DAL.Data;
using DigitalMarketingAgency.DAL.Entities;
using DigitalMarketingAgency.DAL.Enums;
using Microsoft.EntityFrameworkCore;

namespace DigitalMarketingAgency.BLL.Services;

public class InvoiceService : IInvoiceService
{
    private readonly ApplicationDbContext _db;

    public InvoiceService(ApplicationDbContext db) => _db = db;

    internal static readonly Expression<Func<Invoice, InvoiceDto>> Map = i => new InvoiceDto
    {
        Id = i.Id,
        InvoiceNumber = i.InvoiceNumber,
        CampaignId = i.CampaignId,
        CampaignName = i.Campaign.Name,
        ClientName = i.Campaign.Client.FullName,
        IssueDate = i.IssueDate,
        DueDate = i.DueDate,
        Amount = i.Amount,
        Status = i.Status
    };

    public async Task<List<InvoiceDto>> GetAllAsync(string? search = null, InvoiceStatus? status = null)
    {
        await RefreshOverdueAsync();

        var query = _db.Invoices.AsNoTracking().AsQueryable();
        if (status.HasValue) query = query.Where(i => i.Status == status.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(i => i.InvoiceNumber.Contains(term)
                                     || i.Campaign.Name.Contains(term)
                                     || i.Campaign.Client.FullName.Contains(term));
        }
        return await query.OrderByDescending(i => i.IssueDate).ThenByDescending(i => i.Id).Select(Map).ToListAsync();
    }

    public async Task<InvoiceDto?> GetByIdAsync(int id)
    {
        await RefreshOverdueAsync();
        return await _db.Invoices.AsNoTracking().Where(i => i.Id == id).Select(Map).FirstOrDefaultAsync();
    }

    public async Task<string> GenerateNextInvoiceNumberAsync()
    {
        var prefix = $"INV-{DateTime.Today.Year}-";
        var count = await _db.Invoices.CountAsync(i => i.InvoiceNumber.StartsWith(prefix));
        string number;
        do
        {
            count++;
            number = $"{prefix}{count:0000}";
        } while (await _db.Invoices.AnyAsync(i => i.InvoiceNumber == number));
        return number;
    }

    public async Task<OperationResult> CreateAsync(InvoiceDto dto)
    {
        var errors = await ValidateAsync(dto);
        if (errors.Count > 0) return OperationResult.Fail(errors);

        _db.Invoices.Add(new Invoice
        {
            InvoiceNumber = dto.InvoiceNumber.Trim(),
            CampaignId = dto.CampaignId,
            IssueDate = dto.IssueDate.Date,
            DueDate = dto.DueDate.Date,
            Amount = dto.Amount,
            Status = Normalize(dto.Status, dto.DueDate)
        });
        await _db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    public async Task<OperationResult> UpdateAsync(InvoiceDto dto)
    {
        var entity = await _db.Invoices.FindAsync(dto.Id);
        if (entity == null) return OperationResult.Fail("The invoice does not exist.");

        var errors = await ValidateAsync(dto);
        if (errors.Count > 0) return OperationResult.Fail(errors);

        entity.InvoiceNumber = dto.InvoiceNumber.Trim();
        entity.CampaignId = dto.CampaignId;
        entity.IssueDate = dto.IssueDate.Date;
        entity.DueDate = dto.DueDate.Date;
        entity.Amount = dto.Amount;
        entity.Status = Normalize(dto.Status, dto.DueDate);
        await _db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        var entity = await _db.Invoices.FindAsync(id);
        if (entity == null) return OperationResult.Fail("The invoice does not exist.");

        _db.Invoices.Remove(entity);
        await _db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    /// <summary>Unpaid invoices whose due date has passed become Overdue (and vice versa after an edit).</summary>
    private static InvoiceStatus Normalize(InvoiceStatus status, DateTime dueDate)
    {
        if (status == InvoiceStatus.Paid) return status;
        return dueDate.Date < DateTime.Today ? InvoiceStatus.Overdue : InvoiceStatus.Unpaid;
    }

    private Task<int> RefreshOverdueAsync()
    {
        var today = DateTime.Today;
        return _db.Invoices
            .Where(i => i.Status == InvoiceStatus.Unpaid && i.DueDate < today)
            .ExecuteUpdateAsync(s => s.SetProperty(i => i.Status, InvoiceStatus.Overdue));
    }

    /// <summary>Business rules 8, 9 and 12 for invoices (plus campaign existence).</summary>
    private async Task<List<string>> ValidateAsync(InvoiceDto dto)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(dto.InvoiceNumber))
        {
            errors.Add("Invoice number is required.");
        }
        else
        {
            // Rule 9: invoice numbers must be unique.
            var number = dto.InvoiceNumber.Trim();
            if (await _db.Invoices.AnyAsync(i => i.InvoiceNumber == number && i.Id != dto.Id))
                errors.Add($"Invoice number '{number}' already exists.");
        }

        if (!await _db.Campaigns.AnyAsync(p => p.Id == dto.CampaignId))
            errors.Add("The selected campaign does not exist.");

        // Rule 8: amount must be positive.
        if (dto.Amount <= 0) errors.Add("The invoice amount must be greater than zero.");

        if (dto.DueDate.Date < dto.IssueDate.Date)
            errors.Add("The due date cannot be earlier than the issue date.");

        // Rule 12: valid status.
        if (!Enum.IsDefined(dto.Status)) errors.Add("Invalid invoice status.");

        return errors;
    }
}
