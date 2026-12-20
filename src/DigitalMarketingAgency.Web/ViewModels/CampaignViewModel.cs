using System.ComponentModel.DataAnnotations;
using DigitalMarketingAgency.DAL.Enums;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DigitalMarketingAgency.Web.ViewModels;

public class CampaignViewModel
{
    public int Id { get; set; }

    [Required, StringLength(200), Display(Name = "Campaign name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a client.")]
    [Display(Name = "Client")]
    public int ClientId { get; set; }

    [Display(Name = "Specialist")]
    public int? SpecialistId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a service.")]
    [Display(Name = "Service")]
    public int ServiceId { get; set; }

    [Required, DataType(DataType.Date), Display(Name = "Start date")]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [Required, DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime Deadline { get; set; } = DateTime.Today.AddDays(14);

    [Range(typeof(decimal), "0", "1000000000", ErrorMessage = "Budget must be zero or greater.")]
    public decimal Budget { get; set; }

    public CampaignStatus Status { get; set; } = CampaignStatus.Pending;

    // Display-only values
    public string ClientName { get; set; } = string.Empty;
    public string? SpecialistName { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    // Drop-down data
    [ValidateNever] public IEnumerable<SelectListItem> ClientOptions { get; set; } = Enumerable.Empty<SelectListItem>();
    [ValidateNever] public IEnumerable<SelectListItem> SpecialistOptions { get; set; } = Enumerable.Empty<SelectListItem>();
    [ValidateNever] public IEnumerable<SelectListItem> ServiceOptions { get; set; } = Enumerable.Empty<SelectListItem>();
}

public class CampaignDetailsViewModel
{
    public CampaignViewModel Campaign { get; set; } = new();
    public ClientViewModel? Client { get; set; }
    public List<TaskViewModel> Tasks { get; set; } = new();
    public List<InvoiceViewModel> Invoices { get; set; } = new();
}
