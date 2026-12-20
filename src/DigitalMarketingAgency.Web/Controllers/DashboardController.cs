using DigitalMarketingAgency.BLL.Common;
using DigitalMarketingAgency.BLL.Interfaces;
using DigitalMarketingAgency.Web.Mapping;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalMarketingAgency.Web.Controllers;

[Authorize(Roles = AppRoles.Administrator)]
public class DashboardController : AppControllerBase
{
    private readonly IDashboardService _dashboard;

    public DashboardController(IDashboardService dashboard) => _dashboard = dashboard;

    public async Task<IActionResult> Index()
        => View((await _dashboard.GetAsync()).ToViewModel());
}
