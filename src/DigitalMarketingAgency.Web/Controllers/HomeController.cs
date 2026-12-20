using System.Diagnostics;
using DigitalMarketingAgency.BLL.Common;
using DigitalMarketingAgency.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalMarketingAgency.Web.Controllers;

[AllowAnonymous]
public class HomeController : Controller
{
    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated != true)
            return RedirectToAction("Login", "Account");

        if (User.IsInRole(AppRoles.Administrator))
            return RedirectToAction("Index", "Dashboard");

        return RedirectToAction("Index", "SpecialistPortal");
    }

    public IActionResult Error(int? code)
        => View(new ErrorViewModel { Code = code, RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
