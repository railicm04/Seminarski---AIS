namespace DigitalMarketingAgency.BLL.Common;

internal static class TextExtensions
{
    public static string? NullIfEmpty(this string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
