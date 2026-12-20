using System.ComponentModel.DataAnnotations;

namespace DigitalMarketingAgency.Web.ViewModels;

public class ServiceViewModel
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Range(typeof(decimal), "0", "1000000000", ErrorMessage = "Base price must be zero or greater.")]
    [Display(Name = "Base price")]
    public decimal BasePrice { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}
