using System.ComponentModel.DataAnnotations;
using DigitalMarketingAgency.DAL.Enums;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DigitalMarketingAgency.Web.ViewModels;

public class TaskViewModel
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a campaign.")]
    [Display(Name = "Campaign")]
    public int CampaignId { get; set; }

    [Display(Name = "Assigned specialist")]
    public int? AssignedSpecialistId { get; set; }

    [Required, DataType(DataType.Date), Display(Name = "Due date")]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime DueDate { get; set; } = DateTime.Today.AddDays(7);

    public MarketingTaskStatus Status { get; set; } = MarketingTaskStatus.Pending;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    public string CampaignName { get; set; } = string.Empty;
    public string? AssignedSpecialistName { get; set; }

    [ValidateNever] public IEnumerable<SelectListItem> CampaignOptions { get; set; } = Enumerable.Empty<SelectListItem>();
    [ValidateNever] public IEnumerable<SelectListItem> SpecialistOptions { get; set; } = Enumerable.Empty<SelectListItem>();
}
