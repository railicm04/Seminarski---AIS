using DigitalMarketingAgency.DAL.Enums;

namespace DigitalMarketingAgency.DAL.Entities;

public class Campaign
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;

    public int? SpecialistId { get; set; }
    public Specialist? Specialist { get; set; }

    public int ServiceId { get; set; }
    public Service Service { get; set; } = null!;

    public DateTime StartDate { get; set; }
    public DateTime Deadline { get; set; }
    public decimal Budget { get; set; }
    public CampaignStatus Status { get; set; } = CampaignStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<MarketingTask> Tasks { get; set; } = new List<MarketingTask>();
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}
