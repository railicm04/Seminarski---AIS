using DigitalMarketingAgency.BLL.DTOs;

namespace DigitalMarketingAgency.BLL.Interfaces;

public interface ISpecialistService : ICrudService<SpecialistDto>
{
    Task<List<SpecialistDto>> GetAllAsync(string? search = null);
}
