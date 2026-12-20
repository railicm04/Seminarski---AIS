using DigitalMarketingAgency.BLL.DTOs;
using DigitalMarketingAgency.DAL.Enums;

namespace DigitalMarketingAgency.BLL.Interfaces;

public interface ICampaignService : ICrudService<CampaignDto>
{
    Task<List<CampaignDto>> GetAllAsync(string? search = null, CampaignStatus? status = null);
    Task<CampaignDetailsDto?> GetDetailsAsync(int id);

    /// <summary>Campaigns the given Identity user (a specialist) is assigned to.</summary>
    Task<List<CampaignDto>> GetForSpecialistAsync(string userId);

    /// <summary>Returns null when the campaign does not exist or the specialist has no access to it.</summary>
    Task<CampaignDetailsDto?> GetDetailsForSpecialistAsync(int campaignId, string userId);
}
