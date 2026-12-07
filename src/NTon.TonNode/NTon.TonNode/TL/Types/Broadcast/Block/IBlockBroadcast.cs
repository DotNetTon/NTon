using System.Text.Json.Serialization;
using NTon.Base.TLB.Blocks;
using NTon.TonNode.TLB.Blocks;

namespace NTon.TonNode.TL;

public interface IBlockBroadcast
{
    [JsonPropertyName("id")]
    TonNodeBlockIdExt Id { get; }

    [JsonPropertyName("signatures")]
    ITLSignatureSet Signatures { get; }

    [JsonPropertyName("proof")]
    BlockProof Proof { get; }

    [JsonPropertyName("data")]
    Block Data { get; }
}