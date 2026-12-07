using System.Text.Json.Serialization;
using NTon.Json;
using NTon.TonNode.TL;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/BlockRaw</remarks>
public readonly record struct TonApiBlockIdExt : IBlockIdExt
{
    [JsonPropertyName("workchain")]
    public Workchain Workchain { get; init; }

    [JsonConverter(typeof(HexNumberJsonConverter<long>))]
    [JsonPropertyName("shard")]
    public long Shard { get; init; }

    [JsonPropertyName("seqno")]
    public uint SeqNo { get; init; }

    [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
    [JsonPropertyName("root_hash")]
    public Hash RootHash { get; init; }

    [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
    [JsonPropertyName("file_hash")]
    public Hash FileHash { get; init; }
}