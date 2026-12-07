using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.shardBlockProof " +
    "masterchain_id:tonNode.blockIdExt " +
    "links:(vector liteServer.shardBlockLink) " +
    "= liteServer.ShardBlockProof"
)]
public record ShardBlockProof : TLSchema<ShardBlockProof>, ILiteServerResponse
{
    public required TonNodeBlockIdExt MasterchainId { get; init; }
    public required IReadOnlyList<ShardBlockLink> Links { get; init; }

    /// <inheritdoc/>
    public ShardBlockProof() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ShardBlockProof(ref TLReader reader)
    {
        MasterchainId = new(ref reader);
        Links = reader.ReadSchemas<ShardBlockLink>().AsReadOnly();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            MasterchainId.GetPayloadSize(false) +
            ITLSchema.GetPayloadSize(Links, false);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(MasterchainId, false);
        writer.WriteSchemas(Links, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new ShardBlockProof(ref reader);
}