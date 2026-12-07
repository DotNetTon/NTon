using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/AccountAddress</remarks>
public readonly record struct TonApiAccountAddress
{
    [JsonPropertyName("address")]
    public Address Address { get; init; }

    /// <inheritdoc cref="TonApiAccount.Name"/>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <inheritdoc cref="TonApiAccount.IsScam"/>
    [JsonPropertyName("is_scam")]
    public bool IsScam { get; init; }

    /// <inheritdoc cref="TonApiAccount.Icon"/>
    [JsonPropertyName("icon")]
    public string? Icon { get; init; }

    /// <inheritdoc cref="TonApiAccount.IsWallet"/>
    [JsonPropertyName("is_wallet")]
    public bool IsWallet { get; init; }
}