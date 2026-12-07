using System.Text.Json.Serialization;
using NTon.TLB.Cells.Bag;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

public readonly record struct TonApiShardBlockProof
{
    [JsonPropertyName("masterchain_id")]
    public TonApiBlockIdExt MasterchainId { get; init; }

    [JsonPropertyName("links")]
    public IReadOnlyList<Link> Links { get; init; }
    public readonly record struct Link
    {
        [JsonPropertyName("id")]
        public TonApiBlockIdExt Id { get; init; }

        [BytesJsonConverter<BoC>(BytesEncoding.Hex)]
        [JsonPropertyName("proof")]
        public BoC Proof { get; init; }
    }
}