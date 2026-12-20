using DigitalMarketingAgency.DAL.Enums;

namespace DigitalMarketingAgency.BLL.DTOs;

public class InvoiceDto
{
    public int Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public int CampaignId { get; set; }
    public string CampaignName { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime DueDate { get; set; }
    public decimal Amount { get; set; }
    public InvoiceStatus Status { get; set; }
}
