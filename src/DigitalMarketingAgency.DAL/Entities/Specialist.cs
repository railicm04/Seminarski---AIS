namespace DigitalMarketingAgency.DAL.Entities;

public class Specialist
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Specialization { get; set; }
    public bool IsActive { get; set; } = true;

    /// <summary>Identity account linked to this specialist (set when the specialist registers).</summary>
    public string? ApplicationUserId { get; set; }
    public ApplicationUser? ApplicationUser { get; set; }

    public ICollection<Campaign> Campaigns { get; set; } = new List<Campaign>();
    public ICollection<MarketingTask> Tasks { get; set; } = new List<MarketingTask>();
}
