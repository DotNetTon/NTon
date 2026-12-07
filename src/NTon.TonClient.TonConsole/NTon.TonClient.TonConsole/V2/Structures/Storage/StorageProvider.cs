using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A trace.
/// </summary>
/// <remarks>Schema name: #/components/schemas/StorageProvider</remarks>
public readonly record struct StorageProvider
{
    [JsonPropertyName("accept_new_contracts")]
    public bool AcceptNewContracts { get; init; }

    [JsonPropertyName("address")]
    public Address Address { get; init; }

    [JsonPropertyName("max_span")]
    public long MaxSpan { get; init; }

    [JsonPropertyName("maximal_file_size")]
    public ulong MaximalFileSize { get; init; }

    [JsonPropertyName("minimal_file_size")]
    public ulong MinimalFileSize { get; init; }

    [JsonPropertyName("rate_per_mb_day")]
    public Grams RatePerMbDay { get; init; }
}