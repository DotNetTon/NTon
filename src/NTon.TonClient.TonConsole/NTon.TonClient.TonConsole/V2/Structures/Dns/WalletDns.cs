using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/WalletDNS</remarks>
public readonly record struct WalletDns
{
    [JsonPropertyName("account")]
    public TonApiAccountAddress Account { get; init; }

    [JsonPropertyName("address")]
    public Address Address { get; init; }

    [JsonPropertyName("has_method_pubkey")]
    public bool HasMethodPubkey { get; init; }

    [JsonPropertyName("has_method_seqno")]
    public bool HasMethodSeqNo { get; init; }

    [JsonPropertyName("is_wallet")]
    public bool IsWallet { get; init; }

    [JsonPropertyName("names")]
    public IReadOnlyList<string> Names { get; init; }
}