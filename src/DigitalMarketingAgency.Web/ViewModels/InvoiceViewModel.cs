using System.ComponentModel.DataAnnotations;
using DigitalMarketingAgency.DAL.Enums;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DigitalMarketingAgency.Web.ViewModels;

public class InvoiceViewModel
{
    public int Id { get; set; }

    [Required, StringLength(50), Display(Name = "Invoice number")]
    public string InvoiceNumber { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Please select a campaign.")]
    [Display(Name = "Campaign")]
    public int CampaignId { get; set; }

    [Required, DataType(DataType.Date), Display(Name = "Issue date")]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime IssueDate { get; set; } = DateTime.Today;

    [Required, DataType(DataType.Date), Display(Name = "Due date")]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime DueDate { get; set; } = DateTime.Today.AddDays(30);

    [Range(typeof(decimal), "0.01", "1000000000", ErrorMessage = "Amount must be greater than zero.")]
    public decimal Amount { get; set; }

    public InvoiceStatus Status { get; set; } = InvoiceStatus.Unpaid;

    public string CampaignName { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;

    [ValidateNever] public IEnumerable<SelectListItem> CampaignOptions { get; set; } = Enumerable.Empty<SelectListItem>();
}
