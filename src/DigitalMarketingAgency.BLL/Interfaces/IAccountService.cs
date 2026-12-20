using DigitalMarketingAgency.BLL.Common;
using DigitalMarketingAgency.BLL.DTOs;

namespace DigitalMarketingAgency.BLL.Interfaces;

public interface IAccountService
{
    Task<OperationResult> LoginAsync(LoginDto dto);
    Task LogoutAsync();
    Task<OperationResult> RegisterAsync(RegisterDto dto);
    Task<ProfileDto?> GetProfileAsync(string userId);
    Task<OperationResult> UpdateProfileAsync(string userId, string fullName);
    Task<OperationResult> ChangePasswordAsync(string userId, ChangePasswordDto dto);
}
