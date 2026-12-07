using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A list of blockchain validators.
/// </summary>
/// <remarks>Schema name: #/components/schemas/Validators</remarks>
public readonly record struct TonApiValidators
{
    [JsonPropertyName("elect_at")]
    public uint ElectAt { get; init; }

    [JsonPropertyName("elect_close")]
    public uint ElectClose { get; init; }

    [JsonPropertyName("min_stake")]
    public Grams MinStake { get; init; }

    [JsonPropertyName("total_stake")]
    public Grams TotalStake { get; init; }

    [JsonPropertyName("validators")]
    public IReadOnlyList<TonApiValidator> Validators { get; init; }
}