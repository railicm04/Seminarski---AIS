using DigitalMarketingAgency.BLL.DTOs;
using DigitalMarketingAgency.BLL.Interfaces;
using DigitalMarketingAgency.Web.Mapping;
using DigitalMarketingAgency.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DigitalMarketingAgency.Web.Controllers;

public class SpecialistsController : CrudController<SpecialistViewModel, SpecialistDto>
{
    private readonly ISpecialistService _service;

    public SpecialistsController(ISpecialistService service) => _service = service;

    protected override ICrudService<SpecialistDto> Crud => _service;
    protected override string EntityName => "specialist";
    protected override SpecialistViewModel ToViewModel(SpecialistDto dto) => dto.ToViewModel();
    protected override SpecialistDto ToDto(SpecialistViewModel viewModel) => viewModel.ToDto();
    protected override int IdOf(SpecialistViewModel viewModel) => viewModel.Id;

    public async Task<IActionResult> Index(string? search)
    {
        ViewData["Search"] = search;
        var items = await _service.GetAllAsync(search);
        return View(items.Select(i => i.ToViewModel()).ToList());
    }
}
