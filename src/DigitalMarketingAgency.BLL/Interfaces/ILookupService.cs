using DigitalMarketingAgency.BLL.DTOs;

namespace DigitalMarketingAgency.BLL.Interfaces;

/// <summary>Provides id/name pairs used to fill drop-down lists.</summary>
public interface ILookupService
{
    Task<List<LookupDto>> GetClientsAsync();
    Task<List<LookupDto>> GetServicesAsync(int? includeId = null);
    Task<List<LookupDto>> GetSpecialistsAsync(int? includeId = null);
    Task<List<LookupDto>> GetCampaignsAsync();
}
