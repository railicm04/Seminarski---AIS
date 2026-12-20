using DigitalMarketingAgency.BLL.DTOs;
using DigitalMarketingAgency.BLL.Interfaces;
using DigitalMarketingAgency.DAL.Enums;
using DigitalMarketingAgency.Web.Mapping;
using DigitalMarketingAgency.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DigitalMarketingAgency.Web.Controllers;

public class CampaignsController : CrudController<CampaignViewModel, CampaignDto>
{
    private readonly ICampaignService _service;
    private readonly ILookupService _lookups;

    public CampaignsController(ICampaignService service, ILookupService lookups)
    {
        _service = service;
        _lookups = lookups;
    }

    protected override ICrudService<CampaignDto> Crud => _service;
    protected override string EntityName => "campaign";
    protected override CampaignViewModel ToViewModel(CampaignDto dto) => dto.ToViewModel();
    protected override CampaignDto ToDto(CampaignViewModel viewModel) => viewModel.ToDto();
    protected override int IdOf(CampaignViewModel viewModel) => viewModel.Id;

    protected override async Task PopulateAsync(CampaignViewModel model)
    {
        model.ClientOptions = (await _lookups.GetClientsAsync()).ToSelectList();
        model.ServiceOptions = (await _lookups.GetServicesAsync(model.ServiceId)).ToSelectList();
        model.SpecialistOptions = (await _lookups.GetSpecialistsAsync(model.SpecialistId)).ToSelectList();
    }

    public async Task<IActionResult> Index(string? search, CampaignStatus? status)
    {
        ViewData["Search"] = search;
        ViewData["Status"] = status?.ToString();
        var items = await _service.GetAllAsync(search, status);
        return View(items.Select(i => i.ToViewModel()).ToList());
    }

    public async Task<IActionResult> Details(int id)
    {
        var details = await _service.GetDetailsAsync(id);
        if (details == null) return NotFound();
        return View(details.ToViewModel());
    }
}
