using System.Security.Claims;
using DigitalMarketingAgency.BLL.Common;
using Microsoft.AspNetCore.Mvc;

namespace DigitalMarketingAgency.Web.Controllers;

public abstract class AppControllerBase : Controller
{
    protected string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    protected void SetSuccess(string message) => TempData["Success"] = message;
    protected void SetError(string message) => TempData["Error"] = message;

    protected void AddErrors(OperationResult result)
    {
        foreach (var error in result.Errors)
            ModelState.AddModelError(string.Empty, error);
    }
}
