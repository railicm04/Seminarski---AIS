using DigitalMarketingAgency.BLL.DTOs;
using DigitalMarketingAgency.BLL.Interfaces;
using DigitalMarketingAgency.DAL.Enums;
using DigitalMarketingAgency.Web.Mapping;
using DigitalMarketingAgency.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DigitalMarketingAgency.Web.Controllers;

public class TasksController : CrudController<TaskViewModel, TaskDto>
{
    private readonly ITaskService _service;
    private readonly ILookupService _lookups;

    public TasksController(ITaskService service, ILookupService lookups)
    {
        _service = service;
        _lookups = lookups;
    }

    protected override ICrudService<TaskDto> Crud => _service;
    protected override string EntityName => "task";
    protected override TaskViewModel ToViewModel(TaskDto dto) => dto.ToViewModel();
    protected override TaskDto ToDto(TaskViewModel viewModel) => viewModel.ToDto();
    protected override int IdOf(TaskViewModel viewModel) => viewModel.Id;

    protected override async Task PopulateAsync(TaskViewModel model)
    {
        model.CampaignOptions = (await _lookups.GetCampaignsAsync()).ToSelectList();
        model.SpecialistOptions = (await _lookups.GetSpecialistsAsync(model.AssignedSpecialistId)).ToSelectList();
    }

    public async Task<IActionResult> Index(string? search, MarketingTaskStatus? status)
    {
        ViewData["Search"] = search;
        ViewData["Status"] = status?.ToString();
        var items = await _service.GetAllAsync(search, status);
        return View(items.Select(i => i.ToViewModel()).ToList());
    }
}
