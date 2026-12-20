using DigitalMarketingAgency.BLL.DTOs;
using DigitalMarketingAgency.BLL.Interfaces;
using DigitalMarketingAgency.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalMarketingAgency.Web.Controllers;

public class AccountController : AppControllerBase
{
    private readonly IAccountService _accounts;

    public AccountController(IAccountService accounts) => _accounts = accounts;

    [AllowAnonymous, HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(model);

        var result = await _accounts.LoginAsync(new LoginDto
        {
            Email = model.Email,
            Password = model.Password,
            RememberMe = model.RememberMe
        });

        if (!result.Succeeded)
        {
            AddErrors(result);
            return View(model);
        }

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous, HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _accounts.RegisterAsync(new RegisterDto { Email = model.Email, Password = model.Password });
        if (!result.Succeeded)
        {
            AddErrors(result);
            return View(model);
        }

        SetSuccess("Your account was created. Welcome!");
        return RedirectToAction("Index", "Home");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _accounts.LogoutAsync();
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var profile = await _accounts.GetProfileAsync(CurrentUserId);
        if (profile == null) return NotFound();

        return View(new ProfileViewModel
        {
            Email = profile.Email,
            FullName = profile.FullName,
            Role = profile.Role,
            Specialization = profile.Specialization
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(ProfileViewModel model)
    {
        if (ModelState.IsValid)
        {
            var result = await _accounts.UpdateProfileAsync(CurrentUserId, model.FullName);
            if (result.Succeeded)
            {
                SetSuccess("Profile updated.");
                return RedirectToAction(nameof(Profile));
            }
            AddErrors(result);
        }

        // Re-read the read-only fields, which are not posted back.
        var profile = await _accounts.GetProfileAsync(CurrentUserId);
        if (profile != null)
        {
            model.Email = profile.Email;
            model.Role = profile.Role;
            model.Specialization = profile.Specialization;
        }
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            SetError(string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
            return RedirectToAction(nameof(Profile));
        }

        var result = await _accounts.ChangePasswordAsync(CurrentUserId, new ChangePasswordDto
        {
            CurrentPassword = model.CurrentPassword,
            NewPassword = model.NewPassword
        });

        if (result.Succeeded) SetSuccess("Password changed.");
        else SetError(string.Join(" ", result.Errors));

        return RedirectToAction(nameof(Profile));
    }

    [AllowAnonymous]
    public IActionResult AccessDenied() => View();
}
