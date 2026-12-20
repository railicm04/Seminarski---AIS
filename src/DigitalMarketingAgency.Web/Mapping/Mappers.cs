using DigitalMarketingAgency.BLL.DTOs;
using DigitalMarketingAgency.Web.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DigitalMarketingAgency.Web.Mapping;

/// <summary>Plain data mapping between BLL DTOs and view models (no business logic).</summary>
public static class Mappers
{
    public static ClientViewModel ToViewModel(this ClientDto d) => new()
    {
        Id = d.Id, FullName = d.FullName, Email = d.Email, Phone = d.Phone, CompanyName = d.CompanyName,
        Address = d.Address, CreatedAt = d.CreatedAt, CampaignCount = d.CampaignCount
    };

    public static ClientDto ToDto(this ClientViewModel v) => new()
    {
        Id = v.Id, FullName = v.FullName, Email = v.Email, Phone = v.Phone, CompanyName = v.CompanyName, Address = v.Address
    };

    public static SpecialistViewModel ToViewModel(this SpecialistDto d) => new()
    {
        Id = d.Id, FullName = d.FullName, Email = d.Email, Phone = d.Phone, Specialization = d.Specialization,
        IsActive = d.IsActive, HasAccount = d.HasAccount
    };

    public static SpecialistDto ToDto(this SpecialistViewModel v) => new()
    {
        Id = v.Id, FullName = v.FullName, Email = v.Email, Phone = v.Phone, Specialization = v.Specialization, IsActive = v.IsActive
    };

    public static ServiceViewModel ToViewModel(this ServiceDto d) => new()
    {
        Id = d.Id, Name = d.Name, Description = d.Description, BasePrice = d.BasePrice, IsActive = d.IsActive
    };

    public static ServiceDto ToDto(this ServiceViewModel v) => new()
    {
        Id = v.Id, Name = v.Name, Description = v.Description, BasePrice = v.BasePrice, IsActive = v.IsActive
    };

    public static CampaignViewModel ToViewModel(this CampaignDto d) => new()
    {
        Id = d.Id, Name = d.Name, Description = d.Description, ClientId = d.ClientId, ClientName = d.ClientName,
        SpecialistId = d.SpecialistId, SpecialistName = d.SpecialistName, ServiceId = d.ServiceId, ServiceName = d.ServiceName,
        StartDate = d.StartDate, Deadline = d.Deadline, Budget = d.Budget, Status = d.Status, CreatedAt = d.CreatedAt
    };

    public static CampaignDto ToDto(this CampaignViewModel v) => new()
    {
        Id = v.Id, Name = v.Name, Description = v.Description, ClientId = v.ClientId, SpecialistId = v.SpecialistId,
        ServiceId = v.ServiceId, StartDate = v.StartDate, Deadline = v.Deadline, Budget = v.Budget, Status = v.Status
    };

    public static TaskViewModel ToViewModel(this TaskDto d) => new()
    {
        Id = d.Id, Title = d.Title, Description = d.Description, CampaignId = d.CampaignId, CampaignName = d.CampaignName,
        AssignedSpecialistId = d.AssignedSpecialistId, AssignedSpecialistName = d.AssignedSpecialistName, DueDate = d.DueDate,
        Status = d.Status, Priority = d.Priority
    };

    public static TaskDto ToDto(this TaskViewModel v) => new()
    {
        Id = v.Id, Title = v.Title, Description = v.Description, CampaignId = v.CampaignId,
        AssignedSpecialistId = v.AssignedSpecialistId, DueDate = v.DueDate, Status = v.Status, Priority = v.Priority
    };

    public static InvoiceViewModel ToViewModel(this InvoiceDto d) => new()
    {
        Id = d.Id, InvoiceNumber = d.InvoiceNumber, CampaignId = d.CampaignId, CampaignName = d.CampaignName,
        ClientName = d.ClientName, IssueDate = d.IssueDate, DueDate = d.DueDate, Amount = d.Amount, Status = d.Status
    };

    public static InvoiceDto ToDto(this InvoiceViewModel v) => new()
    {
        Id = v.Id, InvoiceNumber = v.InvoiceNumber, CampaignId = v.CampaignId, IssueDate = v.IssueDate,
        DueDate = v.DueDate, Amount = v.Amount, Status = v.Status
    };

    public static CampaignDetailsViewModel ToViewModel(this CampaignDetailsDto d) => new()
    {
        Campaign = d.Campaign.ToViewModel(),
        Client = d.Client?.ToViewModel(),
        Tasks = d.Tasks.Select(t => t.ToViewModel()).ToList(),
        Invoices = d.Invoices.Select(i => i.ToViewModel()).ToList()
    };

    public static DashboardViewModel ToViewModel(this DashboardDto d) => new()
    {
        TotalClients = d.TotalClients, TotalCampaigns = d.TotalCampaigns, ActiveCampaigns = d.ActiveCampaigns,
        CompletedCampaigns = d.CompletedCampaigns, TotalSpecialists = d.TotalSpecialists,
        OutstandingInvoices = d.OutstandingInvoices, OutstandingAmount = d.OutstandingAmount,
        OverdueInvoices = d.OverdueInvoices,
        RecentCampaigns = d.RecentCampaigns.Select(p => p.ToViewModel()).ToList()
    };

    public static List<SelectListItem> ToSelectList(this IEnumerable<LookupDto> items)
        => items.Select(i => new SelectListItem(i.Name, i.Id.ToString())).ToList();
}
