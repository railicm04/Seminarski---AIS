using DigitalMarketingAgency.BLL.Common;
using DigitalMarketingAgency.BLL.DTOs;
using DigitalMarketingAgency.DAL.Enums;

namespace DigitalMarketingAgency.BLL.Interfaces;

public interface ITaskService : ICrudService<TaskDto>
{
    Task<List<TaskDto>> GetAllAsync(string? search = null, MarketingTaskStatus? status = null);
    Task<List<TaskDto>> GetForSpecialistAsync(string userId);

    /// <summary>A specialist may only change the status of tasks assigned to them.</summary>
    Task<OperationResult> UpdateStatusForSpecialistAsync(int taskId, string userId, MarketingTaskStatus status);
}
