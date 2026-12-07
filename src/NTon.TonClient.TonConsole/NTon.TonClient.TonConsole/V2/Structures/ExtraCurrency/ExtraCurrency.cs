using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/ExtraCurrency</remarks>
public readonly record struct ExtraCurrency
{
    [JsonPropertyName("amount")]
    public Coins Amount { get; init; }

    [JsonPropertyName("preview")]
    public EcPreview Preview { get; init; }
}