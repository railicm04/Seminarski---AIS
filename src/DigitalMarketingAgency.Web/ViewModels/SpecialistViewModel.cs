using System.ComponentModel.DataAnnotations;

namespace DigitalMarketingAgency.Web.ViewModels;

public class SpecialistViewModel
{
    public int Id { get; set; }

    [Required, StringLength(150), Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [Phone, StringLength(50)]
    public string? Phone { get; set; }

    [StringLength(150)]
    public string? Specialization { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    public bool HasAccount { get; set; }
}
