using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.getConfigAll mode:# id:tonNode.blockIdExt = liteServer.ConfigInfo")]
public record GetConfigAll : TLSchema<GetConfigAll>, ILiteServerRequest<ConfigInfo>
{
    public ConfigInfoMode Mode { get; init; }
    public required TonNodeBlockIdExt Id { get; init; }

    /// <inheritdoc/>
    public GetConfigAll() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public GetConfigAll(ref TLReader reader)
    {
        Mode = (ConfigInfoMode)reader.ReadInt32();
        Id = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + 4 + Id.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((uint)Mode);
        writer.WriteSchema(Id, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetConfigAll(ref reader);
}