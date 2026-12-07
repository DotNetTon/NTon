using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A payload to sign.
/// </summary>
/// <remarks>Schema name: #/components/schemas/SignRawParams</remarks>
public readonly record struct SignRawParams
{
    /// <summary>
    /// Commission for the transaction.
    /// </summary>
    [JsonPropertyName("commission")]
    public Coins Commission { get; init; }

    [JsonPropertyName("from")]
    public Address From { get; init; }

    [JsonPropertyName("messages")]
    public IReadOnlyList<SignRawMessage> Messages { get; init; }

    [JsonPropertyName("relay_address")]
    public Address RelayAddress { get; init; }

    [JsonPropertyName("valid_until")]
    public uint ValidUntil { get; init; }
}