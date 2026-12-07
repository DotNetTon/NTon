using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A domain bid.
/// </summary>
/// <remarks>Schema name: #/components/schemas/DomainBid</remarks>
public readonly record struct DomainBid
{
    [JsonPropertyName("bidder")]
    public TonApiAccountAddress Bidder { get; init; }

    [JsonPropertyName("success")]
    public bool Success { get; init; }

    [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
    [JsonPropertyName("txHash")]
    public Hash TxHash { get; init; }

    [JsonPropertyName("txTime")]
    public uint TxTime { get; init; }

    [JsonPropertyName("value")]
    public Grams Value { get; init; }
}