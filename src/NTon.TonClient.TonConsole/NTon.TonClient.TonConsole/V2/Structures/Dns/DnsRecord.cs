using System.Text.Json.Serialization;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A DNS record.
/// </summary>
/// <remarks>Schema name: #/components/schemas/DnsRecord</remarks>
public readonly record struct DnsRecord
{
    [JsonPropertyName("next_resolver")]
    public Address? NextResolver { get; init; }

    [JsonPropertyName("sites")]
    public IReadOnlyList<string> Sites { get; init; }

    /// <summary>
    /// Ton storage bag id.
    /// </summary>
    [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
    [JsonPropertyName("storage")]
    public Hash? Storage { get; init; }

    [JsonPropertyName("wallet")]
    public WalletDns? Wallet { get; init; }
}