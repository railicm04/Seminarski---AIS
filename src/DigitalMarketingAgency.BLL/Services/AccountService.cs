using DigitalMarketingAgency.BLL.Common;
using DigitalMarketingAgency.BLL.DTOs;
using DigitalMarketingAgency.BLL.Interfaces;
using DigitalMarketingAgency.DAL.Data;
using DigitalMarketingAgency.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DigitalMarketingAgency.BLL.Services;

/// <summary>Wraps ASP.NET Core Identity so the presentation layer never touches Identity/DAL types.</summary>
public class AccountService : IAccountService
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly SignInManager<ApplicationUser> _signIn;
    private readonly ApplicationDbContext _db;

    public AccountService(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn, ApplicationDbContext db)
    {
        _users = users;
        _signIn = signIn;
        _db = db;
    }

    public async Task<OperationResult> LoginAsync(LoginDto dto)
    {
        const string invalid = "Invalid email or password.";

        var user = await _users.FindByEmailAsync(dto.Email);
        if (user == null) return OperationResult.Fail(invalid);

        var result = await _signIn.PasswordSignInAsync(user, dto.Password, dto.RememberMe, lockoutOnFailure: true);
        if (result.Succeeded) return OperationResult.Ok();
        if (result.IsLockedOut) return OperationResult.Fail("Too many failed attempts. The account is temporarily locked.");
        return OperationResult.Fail(invalid);
    }

    public Task LogoutAsync() => _signIn.SignOutAsync();

    /// <summary>
    /// Self-registration is limited to specialists: the e-mail must belong to an active specialist record that an
    /// administrator created and that has no account yet. The new account receives the Specialist role.
    /// </summary>
    public async Task<OperationResult> RegisterAsync(RegisterDto dto)
    {
        var email = dto.Email.Trim();
        var specialist = await _db.Specialists.FirstOrDefaultAsync(d => d.Email == email);

        if (specialist == null || !specialist.IsActive)
            return OperationResult.Fail("Registration is only available to specialists added by an administrator. Please contact your administrator.");

        if (specialist.ApplicationUserId != null)
            return OperationResult.Fail("An account for this specialist already exists.");

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = specialist.FullName,
            EmailConfirmed = true
        };

        var create = await _users.CreateAsync(user, dto.Password);
        if (!create.Succeeded) return OperationResult.Fail(create.Errors.Select(e => e.Description));

        var role = await _users.AddToRoleAsync(user, AppRoles.Specialist);
        if (!role.Succeeded)
        {
            await _users.DeleteAsync(user);
            return OperationResult.Fail(role.Errors.Select(e => e.Description));
        }

        specialist.ApplicationUserId = user.Id;
        await _db.SaveChangesAsync();

        await _signIn.SignInAsync(user, isPersistent: false);
        return OperationResult.Ok();
    }

    public async Task<ProfileDto?> GetProfileAsync(string userId)
    {
        var user = await _users.FindByIdAsync(userId);
        if (user == null) return null;

        var roles = await _users.GetRolesAsync(user);
        var specialization = await _db.Specialists.AsNoTracking()
            .Where(d => d.ApplicationUserId == userId)
            .Select(d => d.Specialization)
            .FirstOrDefaultAsync();

        return new ProfileDto
        {
            Email = user.Email ?? string.Empty,
            FullName = user.FullName,
            Role = string.Join(", ", roles),
            Specialization = specialization
        };
    }

    public async Task<OperationResult> UpdateProfileAsync(string userId, string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName)) return OperationResult.Fail("Full name is required.");

        var user = await _users.FindByIdAsync(userId);
        if (user == null) return OperationResult.Fail("The user does not exist.");

        user.FullName = fullName.Trim();
        var result = await _users.UpdateAsync(user);
        if (!result.Succeeded) return OperationResult.Fail(result.Errors.Select(e => e.Description));

        var specialist = await _db.Specialists.FirstOrDefaultAsync(d => d.ApplicationUserId == userId);
        if (specialist != null)
        {
            specialist.FullName = user.FullName;
            await _db.SaveChangesAsync();
        }
        return OperationResult.Ok();
    }

    public async Task<OperationResult> ChangePasswordAsync(string userId, ChangePasswordDto dto)
    {
        var user = await _users.FindByIdAsync(userId);
        if (user == null) return OperationResult.Fail("The user does not exist.");

        var result = await _users.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
        if (!result.Succeeded) return OperationResult.Fail(result.Errors.Select(e => e.Description));

        await _signIn.RefreshSignInAsync(user);
        return OperationResult.Ok();
    }
}
