using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/Account</remarks>
public readonly record struct TonApiAccount
{
    [JsonPropertyName("address")]
    public Address Address { get; init; }

    [JsonPropertyName("balance")]
    public Grams Balance { get; init; }

    [JsonPropertyName("extra_balance")]
    public IReadOnlyList<ExtraCurrency>? ExtraBalance { get; init; }

    [JsonPropertyName("currencies_balance")]
    public IReadOnlyDictionary<string, Coins>? CurrenciesBalance { get; init; }

    /// <summary>
    /// Unix timestamp.
    /// </summary>
    [JsonPropertyName("last_activity")]
    public uint LastActivity { get; init; }

    [JsonPropertyName("status")]
    public TonApiAccountStatus Status { get; init; }

    [JsonPropertyName("interfaces")]
    public IReadOnlyList<string>? Interfaces { get; init; }

    /// <summary>
    /// Display name.
    /// <para>Data collected from different sources like moderation lists, dns, collections names and over.</para>
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Is this account was marked as part of scammers activity.
    /// </summary>
    [JsonPropertyName("is_scam")]
    public bool? IsScam { get; init; }

    [JsonPropertyName("icon")]
    public string? Icon { get; init; }

    [JsonPropertyName("memo_required")]
    public bool? MemoRequired { get; init; }

    [JsonPropertyName("get_methods")]
    public IReadOnlyList<string> GetMethods { get; init; }

    [JsonPropertyName("is_suspended")]
    public bool? IsSuspended { get; init; }

    [JsonPropertyName("is_wallet")]
    public bool IsWallet { get; init; }
}