using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.getShardBlockProof id:tonNode.blockIdExt = liteServer.ShardBlockProof")]
public record GetShardBlockProof : TLSchema<GetShardBlockProof>, ILiteServerRequest<ShardBlockProof>
{
    public required TonNodeBlockIdExt Id { get; init; }

    /// <inheritdoc/>
    public GetShardBlockProof() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public GetShardBlockProof(ref TLReader reader) => Id = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Id.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetShardBlockProof(ref reader);
}