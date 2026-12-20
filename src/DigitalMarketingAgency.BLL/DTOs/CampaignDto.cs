using DigitalMarketingAgency.DAL.Enums;

namespace DigitalMarketingAgency.BLL.DTOs;

public class CampaignDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public int? SpecialistId { get; set; }
    public string? SpecialistName { get; set; }
    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime Deadline { get; set; }
    public decimal Budget { get; set; }
    public CampaignStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CampaignDetailsDto
{
    public CampaignDto Campaign { get; set; } = new();
    public ClientDto? Client { get; set; }
    public List<TaskDto> Tasks { get; set; } = new();
    public List<InvoiceDto> Invoices { get; set; } = new();
}
