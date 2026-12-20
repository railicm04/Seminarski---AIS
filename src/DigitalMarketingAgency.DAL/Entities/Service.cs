namespace DigitalMarketingAgency.DAL.Entities;

public class Service
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal BasePrice { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Campaign> Campaigns { get; set; } = new List<Campaign>();
}
