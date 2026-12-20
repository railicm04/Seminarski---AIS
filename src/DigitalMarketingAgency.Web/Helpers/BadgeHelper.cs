namespace DigitalMarketingAgency.Web.Helpers;

public static class BadgeHelper
{
    /// <summary>Bootstrap badge classes for a status / priority name.</summary>
    public static string For(object? value) => value?.ToString() switch
    {
        "Pending" => "text-bg-secondary",
        "InProgress" => "text-bg-primary",
        "Completed" => "text-bg-success",
        "Cancelled" => "text-bg-dark",
        "Unpaid" => "text-bg-warning",
        "Paid" => "text-bg-success",
        "Overdue" => "text-bg-danger",
        "Low" => "text-bg-secondary",
        "Medium" => "text-bg-info",
        "High" => "text-bg-danger",
        _ => "text-bg-light"
    };

    public static string Label(object? value)
    {
        var text = value?.ToString() ?? string.Empty;
        return text == "InProgress" ? "In progress" : text;
    }
}
