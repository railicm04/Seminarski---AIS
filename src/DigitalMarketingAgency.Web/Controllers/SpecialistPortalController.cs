using DigitalMarketingAgency.BLL.Common;
using DigitalMarketingAgency.BLL.Interfaces;
using DigitalMarketingAgency.DAL.Enums;
using DigitalMarketingAgency.Web.Mapping;
using DigitalMarketingAgency.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalMarketingAgency.Web.Controllers;

/// <summary>Area for users in the Specialist role: only their own campaigns and tasks are reachable.</summary>
[Authorize(Roles = AppRoles.Specialist)]
public class SpecialistPortalController : AppControllerBase
{
    private readonly ICampaignService _campaigns;
    private readonly ITaskService _tasks;

    public SpecialistPortalController(ICampaignService campaigns, ITaskService tasks)
    {
        _campaigns = campaigns;
        _tasks = tasks;
    }

    public async Task<IActionResult> Index()
    {
        var model = new SpecialistPortalViewModel
        {
            Campaigns = (await _campaigns.GetForSpecialistAsync(CurrentUserId)).Select(p => p.ToViewModel()).ToList(),
            Tasks = (await _tasks.GetForSpecialistAsync(CurrentUserId)).Select(t => t.ToViewModel()).ToList()
        };
        return View(model);
    }

    public async Task<IActionResult> Campaign(int id)
    {
        var details = await _campaigns.GetDetailsForSpecialistAsync(id, CurrentUserId);
        if (details == null) return NotFound();
        return View(details.ToViewModel());
    }

    public async Task<IActionResult> Tasks()
    {
        var tasks = await _tasks.GetForSpecialistAsync(CurrentUserId);
        return View(tasks.Select(t => t.ToViewModel()).ToList());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateTaskStatus(int id, MarketingTaskStatus status, string? returnTo)
    {
        var result = await _tasks.UpdateStatusForSpecialistAsync(id, CurrentUserId, status);
        if (result.Succeeded) SetSuccess("Task status updated.");
        else SetError(string.Join(" ", result.Errors));

        if (!string.IsNullOrEmpty(returnTo) && Url.IsLocalUrl(returnTo))
            return LocalRedirect(returnTo);
        return RedirectToAction(nameof(Tasks));
    }
}
