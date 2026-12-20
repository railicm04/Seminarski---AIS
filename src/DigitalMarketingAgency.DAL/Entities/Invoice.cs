using DigitalMarketingAgency.DAL.Enums;

namespace DigitalMarketingAgency.DAL.Entities;

public class Invoice
{
    public int Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;

    public int CampaignId { get; set; }
    public Campaign Campaign { get; set; } = null!;

    public DateTime IssueDate { get; set; }
    public DateTime DueDate { get; set; }
    public decimal Amount { get; set; }
    public InvoiceStatus Status { get; set; } = InvoiceStatus.Unpaid;
}
