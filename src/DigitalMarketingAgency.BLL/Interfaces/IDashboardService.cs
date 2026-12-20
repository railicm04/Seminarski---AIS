using DigitalMarketingAgency.BLL.DTOs;

namespace DigitalMarketingAgency.BLL.Interfaces;

public interface IDashboardService
{
    Task<DashboardDto> GetAsync();
}
