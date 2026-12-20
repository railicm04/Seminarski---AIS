using DigitalMarketingAgency.BLL.DTOs;
using DigitalMarketingAgency.BLL.Interfaces;
using DigitalMarketingAgency.Web.Mapping;
using DigitalMarketingAgency.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DigitalMarketingAgency.Web.Controllers;

public class ServicesController : CrudController<ServiceViewModel, ServiceDto>
{
    private readonly IServiceService _service;

    public ServicesController(IServiceService service) => _service = service;

    protected override ICrudService<ServiceDto> Crud => _service;
    protected override string EntityName => "service";
    protected override ServiceViewModel ToViewModel(ServiceDto dto) => dto.ToViewModel();
    protected override ServiceDto ToDto(ServiceViewModel viewModel) => viewModel.ToDto();
    protected override int IdOf(ServiceViewModel viewModel) => viewModel.Id;

    public async Task<IActionResult> Index(string? search)
    {
        ViewData["Search"] = search;
        var items = await _service.GetAllAsync(search);
        return View(items.Select(i => i.ToViewModel()).ToList());
    }
}
