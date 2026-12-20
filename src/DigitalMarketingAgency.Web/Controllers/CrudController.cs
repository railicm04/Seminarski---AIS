using DigitalMarketingAgency.BLL.Common;
using DigitalMarketingAgency.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalMarketingAgency.Web.Controllers;

/// <summary>
/// Shared Create / Edit / Delete behaviour for the administrative controllers.
/// Controllers stay thin: they only map between view models and DTOs and call the BLL.
/// </summary>
[Authorize(Roles = AppRoles.Administrator)]
public abstract class CrudController<TViewModel, TDto> : AppControllerBase
    where TViewModel : class, new()
    where TDto : class
{
    protected abstract ICrudService<TDto> Crud { get; }
    protected abstract string EntityName { get; }
    protected abstract TViewModel ToViewModel(TDto dto);
    protected abstract TDto ToDto(TViewModel viewModel);
    protected abstract int IdOf(TViewModel viewModel);

    /// <summary>Fills drop-down lists etc. before a form is (re)displayed.</summary>
    protected virtual Task PopulateAsync(TViewModel viewModel) => Task.CompletedTask;

    protected virtual Task<TViewModel> NewViewModelAsync() => Task.FromResult(new TViewModel());

    [HttpGet]
    public virtual async Task<IActionResult> Create()
    {
        var model = await NewViewModelAsync();
        await PopulateAsync(model);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public virtual async Task<IActionResult> Create(TViewModel model)
    {
        if (ModelState.IsValid)
        {
            var result = await Crud.CreateAsync(ToDto(model));
            if (result.Succeeded)
            {
                SetSuccess($"The {EntityName} was created successfully.");
                return RedirectToAction("Index");
            }
            AddErrors(result);
        }

        await PopulateAsync(model);
        return View(model);
    }

    [HttpGet]
    public virtual async Task<IActionResult> Edit(int id)
    {
        var dto = await Crud.GetByIdAsync(id);
        if (dto == null) return NotFound();

        var model = ToViewModel(dto);
        await PopulateAsync(model);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public virtual async Task<IActionResult> Edit(int id, TViewModel model)
    {
        if (id != IdOf(model)) return BadRequest();

        if (ModelState.IsValid)
        {
            var result = await Crud.UpdateAsync(ToDto(model));
            if (result.Succeeded)
            {
                SetSuccess($"The {EntityName} was updated successfully.");
                return RedirectToAction("Index");
            }
            AddErrors(result);
        }

        await PopulateAsync(model);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public virtual async Task<IActionResult> Delete(int id)
    {
        var result = await Crud.DeleteAsync(id);
        if (result.Succeeded)
            SetSuccess($"The {EntityName} was deleted.");
        else
            SetError(string.Join(" ", result.Errors));

        return RedirectToAction("Index");
    }
}
