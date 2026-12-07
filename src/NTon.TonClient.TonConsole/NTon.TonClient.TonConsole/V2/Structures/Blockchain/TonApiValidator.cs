using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A blockchain validator.
/// </summary>
/// <remarks>Schema name: #/components/schemas/Validator</remarks>
public readonly record struct TonApiValidator
{
    [JsonPropertyName("address")]
    public Address Address { get; init; }

    [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
    [JsonPropertyName("adnl_address")]
    public Hash AdnlAddress { get; init; }

    [JsonPropertyName("max_factor")]
    public long MaxFactor { get; init; }

    [JsonPropertyName("stake")]
    public Grams Stake { get; init; }
}