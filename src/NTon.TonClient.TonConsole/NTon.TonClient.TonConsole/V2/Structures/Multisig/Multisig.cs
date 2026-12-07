using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// An account's multisig.
/// </summary>
/// <remarks>Schema name: #/components/schemas/Multisig</remarks>
public readonly record struct Multisig
{
    [JsonPropertyName("address")]
    public Address Address { get; init; }

    [JsonPropertyName("orders")]
    public IReadOnlyList<MultisigOrder> Orders { get; init; }

    [JsonPropertyName("proposers")]
    public IReadOnlyList<Address> Proposers { get; init; }

    [JsonPropertyName("seqno")]
    public uint SeqNo { get; init; }

    [JsonPropertyName("signers")]
    public IReadOnlyList<Address> Signers { get; init; }

    [JsonPropertyName("threshold")]
    public int Threshold { get; init; }
}