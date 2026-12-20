namespace DigitalMarketingAgency.BLL.Common;

/// <summary>Result of a business operation. Errors are user-presentable messages.</summary>
public class OperationResult
{
    public List<string> Errors { get; } = new();
    public bool Succeeded => Errors.Count == 0;

    public static OperationResult Ok() => new();

    public static OperationResult Fail(string error)
    {
        var result = new OperationResult();
        result.Errors.Add(error);
        return result;
    }

    public static OperationResult Fail(IEnumerable<string> errors)
    {
        var result = new OperationResult();
        result.Errors.AddRange(errors);
        return result;
    }
}
