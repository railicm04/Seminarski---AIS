using DigitalMarketingAgency.BLL.DTOs;
using DigitalMarketingAgency.BLL.Interfaces;
using DigitalMarketingAgency.DAL.Enums;
using DigitalMarketingAgency.Web.Mapping;
using DigitalMarketingAgency.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DigitalMarketingAgency.Web.Controllers;

public class InvoicesController : CrudController<InvoiceViewModel, InvoiceDto>
{
    private readonly IInvoiceService _service;
    private readonly ILookupService _lookups;

    public InvoicesController(IInvoiceService service, ILookupService lookups)
    {
        _service = service;
        _lookups = lookups;
    }

    protected override ICrudService<InvoiceDto> Crud => _service;
    protected override string EntityName => "invoice";
    protected override InvoiceViewModel ToViewModel(InvoiceDto dto) => dto.ToViewModel();
    protected override InvoiceDto ToDto(InvoiceViewModel viewModel) => viewModel.ToDto();
    protected override int IdOf(InvoiceViewModel viewModel) => viewModel.Id;

    protected override async Task<InvoiceViewModel> NewViewModelAsync()
        => new() { InvoiceNumber = await _service.GenerateNextInvoiceNumberAsync() };

    protected override async Task PopulateAsync(InvoiceViewModel model)
        => model.CampaignOptions = (await _lookups.GetCampaignsAsync()).ToSelectList();

    public async Task<IActionResult> Index(string? search, InvoiceStatus? status)
    {
        ViewData["Search"] = search;
        ViewData["Status"] = status?.ToString();
        var items = await _service.GetAllAsync(search, status);
        return View(items.Select(i => i.ToViewModel()).ToList());
    }
}
