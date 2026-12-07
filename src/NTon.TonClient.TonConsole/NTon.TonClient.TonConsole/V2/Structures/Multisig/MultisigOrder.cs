using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/MultisigOrder</remarks>
public readonly record struct MultisigOrder
{
    [JsonPropertyName("address")]
    public Address Address { get; init; }

    [JsonPropertyName("approvals_num")]
    public int ApprovalsNum { get; init; }

    [JsonPropertyName("creation_date")]
    public uint CreationDate { get; init; }

    [JsonPropertyName("expiration_date")]
    public uint ExpirationDate { get; init; }

    [JsonPropertyName("order_seqno")]
    public uint OrderSeqNo { get; init; }

    [JsonPropertyName("risk")]
    public Risk Risk { get; init; }

    [JsonPropertyName("sent_for_execution")]
    public bool SentForExecution { get; init; }

    [JsonPropertyName("signed_by")]
    public IReadOnlyList<Address> SignedBy { get; init; }

    [JsonPropertyName("signers")]
    public IReadOnlyList<Address> Signers { get; init; }

    [JsonPropertyName("threshold")]
    public int Threshold { get; init; }
}