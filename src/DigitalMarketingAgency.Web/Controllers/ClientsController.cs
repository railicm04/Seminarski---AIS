using DigitalMarketingAgency.BLL.DTOs;
using DigitalMarketingAgency.BLL.Interfaces;
using DigitalMarketingAgency.Web.Mapping;
using DigitalMarketingAgency.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DigitalMarketingAgency.Web.Controllers;

public class ClientsController : CrudController<ClientViewModel, ClientDto>
{
    private readonly IClientService _service;

    public ClientsController(IClientService service) => _service = service;

    protected override ICrudService<ClientDto> Crud => _service;
    protected override string EntityName => "client";
    protected override ClientViewModel ToViewModel(ClientDto dto) => dto.ToViewModel();
    protected override ClientDto ToDto(ClientViewModel viewModel) => viewModel.ToDto();
    protected override int IdOf(ClientViewModel viewModel) => viewModel.Id;

    public async Task<IActionResult> Index(string? search)
    {
        ViewData["Search"] = search;
        var items = await _service.GetAllAsync(search);
        return View(items.Select(i => i.ToViewModel()).ToList());
    }
}
