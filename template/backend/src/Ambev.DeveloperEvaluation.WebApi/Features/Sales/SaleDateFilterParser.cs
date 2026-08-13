using System.Globalization;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Sales;

internal static class SaleDateFilterParser
{
    private const string DateOnlyFormat = "yyyy-MM-dd";

    public static DateTime? ParseMinimum(string? value) => Parse(value, false).Value;

    public static (DateTime? Value, bool IsExclusive) ParseMaximum(string? value) => Parse(value, true);

    private static (DateTime? Value, bool IsExclusive) Parse(string? value, bool maximum)
    {
        if (string.IsNullOrWhiteSpace(value))
            return (null, false);

        if (DateOnly.TryParseExact(value, DateOnlyFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            var boundary = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            return maximum ? (boundary.AddDays(1), true) : (boundary, false);
        }

        if (DateTimeOffset.TryParse(
                value,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeUniversal,
                out var timestamp))
            return (timestamp.UtcDateTime, false);

        throw new ArgumentException($"'{value}' is not a valid ISO 8601 date or timestamp");
    }
}
