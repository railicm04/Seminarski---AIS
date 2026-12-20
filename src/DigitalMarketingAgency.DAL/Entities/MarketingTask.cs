using DigitalMarketingAgency.DAL.Enums;

namespace DigitalMarketingAgency.DAL.Entities;

/// <summary>
/// The "Task" business entity. Named MarketingTask in code to avoid a clash with
/// System.Threading.Tasks.Task. Stored in the "Tasks" table.
/// </summary>
public class MarketingTask
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    public int CampaignId { get; set; }
    public Campaign Campaign { get; set; } = null!;

    public int? AssignedSpecialistId { get; set; }
    public Specialist? AssignedSpecialist { get; set; }

    public DateTime DueDate { get; set; }
    public MarketingTaskStatus Status { get; set; } = MarketingTaskStatus.Pending;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
}
