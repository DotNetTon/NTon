using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.getAllShardsInfo id:tonNode.blockIdExt = liteServer.AllShardsInfo")]
public record GetAllShardsInfo : TLSchema<GetAllShardsInfo>, ILiteServerRequest<AllShardsInfo>
{
    public required TonNodeBlockIdExt Id { get; init; }

    /// <inheritdoc/>
    public GetAllShardsInfo() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public GetAllShardsInfo(ref TLReader reader) => Id = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Id.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetAllShardsInfo(ref reader);
}