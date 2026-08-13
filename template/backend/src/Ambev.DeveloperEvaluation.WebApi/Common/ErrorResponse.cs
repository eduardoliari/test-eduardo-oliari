namespace Ambev.DeveloperEvaluation.WebApi.Common;

using System.Text.Json.Serialization;

public class ErrorResponse
{
    public string Type { get; set; } = string.Empty;
    public string Error { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyCollection<ErrorDetail>? Errors { get; set; }
}
