namespace DigitalMarketingAgency.Web.ViewModels;

public class DashboardViewModel
{
    public int TotalClients { get; set; }
    public int TotalCampaigns { get; set; }
    public int ActiveCampaigns { get; set; }
    public int CompletedCampaigns { get; set; }
    public int TotalSpecialists { get; set; }
    public int OutstandingInvoices { get; set; }
    public decimal OutstandingAmount { get; set; }
    public int OverdueInvoices { get; set; }
    public List<CampaignViewModel> RecentCampaigns { get; set; } = new();
}

public class SpecialistPortalViewModel
{
    public List<CampaignViewModel> Campaigns { get; set; } = new();
    public List<TaskViewModel> Tasks { get; set; } = new();
}
