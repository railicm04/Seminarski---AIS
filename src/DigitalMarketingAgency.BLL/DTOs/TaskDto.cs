using DigitalMarketingAgency.DAL.Enums;

namespace DigitalMarketingAgency.BLL.DTOs;

public class TaskDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int CampaignId { get; set; }
    public string CampaignName { get; set; } = string.Empty;
    public int? AssignedSpecialistId { get; set; }
    public string? AssignedSpecialistName { get; set; }
    public DateTime DueDate { get; set; }
    public MarketingTaskStatus Status { get; set; }
    public TaskPriority Priority { get; set; }
}
