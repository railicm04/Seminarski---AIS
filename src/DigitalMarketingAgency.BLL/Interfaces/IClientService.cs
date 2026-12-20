using DigitalMarketingAgency.BLL.DTOs;

namespace DigitalMarketingAgency.BLL.Interfaces;

public interface IClientService : ICrudService<ClientDto>
{
    Task<List<ClientDto>> GetAllAsync(string? search = null);
}
