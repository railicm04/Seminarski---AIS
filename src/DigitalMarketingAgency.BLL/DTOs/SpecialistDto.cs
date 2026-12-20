namespace DigitalMarketingAgency.BLL.DTOs;

public class SpecialistDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Specialization { get; set; }
    public bool IsActive { get; set; } = true;
    public bool HasAccount { get; set; }
}
