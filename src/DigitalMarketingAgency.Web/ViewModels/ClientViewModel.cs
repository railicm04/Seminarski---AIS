using System.ComponentModel.DataAnnotations;

namespace DigitalMarketingAgency.Web.ViewModels;

public class ClientViewModel
{
    public int Id { get; set; }

    [Required, StringLength(150), Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [Phone, StringLength(50)]
    public string? Phone { get; set; }

    [StringLength(150), Display(Name = "Company")]
    public string? CompanyName { get; set; }

    [StringLength(300)]
    public string? Address { get; set; }

    public DateTime CreatedAt { get; set; }
    public int CampaignCount { get; set; }
}
