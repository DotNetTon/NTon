using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole;

/// <summary>
/// Some error during request processing.
/// </summary>
public readonly record struct RestApiError
{
    [JsonPropertyName("error")]
    public string Message { get; init; }

    [JsonPropertyName("error_code")]
    public int? ErrorCode { get; init; }
    public override string ToString() => Message + (ErrorCode.HasValue ? $" ({ErrorCode.Value})" : null);
}