using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.getShardInfo " + 
    "id:tonNode.blockIdExt " +
    "workchain:int " +
    "shard:long " +
    "exact:Bool " +
    "= liteServer.ShardInfo"
)]
public record GetShardInfo : TLSchema<GetShardInfo>, ILiteServerRequest<ShardInfo>
{
    public required TonNodeBlockIdExt Id { get; init; }
    public int Workchain { get; init; }
    public long Shard { get; init; }
    public bool Exact { get; init; }

    /// <inheritdoc/>
    public GetShardInfo() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public GetShardInfo(ref TLReader reader)
    {
        Id = new(ref reader);
        Workchain = reader.ReadInt32();
        Shard = reader.ReadInt64();
        Exact = reader.ReadBool();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Id.GetPayloadSize(false) + 16;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.Write(Workchain);
        writer.Write(Shard);
        writer.Write(Exact);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetShardInfo(ref reader);
}