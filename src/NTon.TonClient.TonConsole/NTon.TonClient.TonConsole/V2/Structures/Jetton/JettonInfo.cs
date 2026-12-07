using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A Jetton info.
/// </summary>
/// <remarks>Schema name: #/components/schemas/JettonInfo</remarks>
public readonly record struct JettonInfo
{
    [JsonPropertyName("admin")]
    public TonApiAccountAddress? Admin { get; init; }

    [JsonPropertyName("holders_count")]
    public uint HoldersCount { get; init; }

    [JsonPropertyName("metadata")]
    public JettonMetadata Metadata { get; init; }

    [JsonPropertyName("mintable")]
    public bool Mintable { get; init; }

    [JsonPropertyName("preview")]
    public string Preview { get; init; }

    [JsonPropertyName("total_supply")]
    public Coins TotalSupply { get; init; }

    [JsonPropertyName("verification")]
    public JettonVerificationType Verification { get; init; }
}