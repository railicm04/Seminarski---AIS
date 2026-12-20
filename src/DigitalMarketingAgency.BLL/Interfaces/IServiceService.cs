using DigitalMarketingAgency.BLL.DTOs;

namespace DigitalMarketingAgency.BLL.Interfaces;

public interface IServiceService : ICrudService<ServiceDto>
{
    Task<List<ServiceDto>> GetAllAsync(string? search = null);
}
