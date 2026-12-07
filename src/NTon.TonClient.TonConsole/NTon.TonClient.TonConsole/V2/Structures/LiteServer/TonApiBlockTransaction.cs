using System.Text.Json.Serialization;
using NTon.TLB.Cells.Bag;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

public readonly record struct TonApiBlockTransaction
{
    [JsonPropertyName("id")]
    public TonApiBlockIdExt Id { get; init; }

    [JsonPropertyName("req_count")]
    public uint ReqCount { get; init; }

    [JsonPropertyName("incomplete")]
    public bool Incomplete { get; init; }

    [JsonPropertyName("ids")]
    public IReadOnlyList<TonApiTransactionId> Ids { get; init; }

    [BytesJsonConverter<BoC>(BytesEncoding.Hex)]
    [JsonPropertyName("proof")]
    public BoC Proof { get; init; }
}