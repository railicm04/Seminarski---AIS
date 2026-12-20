using DigitalMarketingAgency.BLL.Common;

namespace DigitalMarketingAgency.BLL.Interfaces;

public interface ICrudService<TDto> where TDto : class
{
    Task<TDto?> GetByIdAsync(int id);
    Task<OperationResult> CreateAsync(TDto dto);
    Task<OperationResult> UpdateAsync(TDto dto);
    Task<OperationResult> DeleteAsync(int id);
}
