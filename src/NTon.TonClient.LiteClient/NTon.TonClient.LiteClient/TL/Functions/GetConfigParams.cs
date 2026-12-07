using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.getConfigParams " +
    "mode:# " +
    "id:tonNode.blockIdExt " +
    "param_list:(vector int) " +
    "= liteServer.ConfigInfo"
)]
public record GetConfigParams : TLSchema<GetConfigParams>, ILiteServerRequest<ConfigInfo>
{
    public ConfigInfoMode Mode { get; init; }
    public required TonNodeBlockIdExt Id { get; init; }
    public required IReadOnlyList<int> ParamList { get; init; }

    /// <inheritdoc/>
    public GetConfigParams() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public GetConfigParams(ref TLReader reader)
    {
        Mode = (ConfigInfoMode)reader.ReadUInt32();
        Id = new(ref reader);

        List<int> paramsList = new(reader.ReadVectorSize());

        for (int i = 0; i < paramsList.Capacity; i++)
            paramsList.Add(reader.ReadInt32());

        ParamList = paramsList.AsReadOnly();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Id.GetPayloadSize(false) + 8 + 4 * ParamList.Count;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((uint)Mode);
        writer.WriteSchema(Id, false);
        writer.Write(ParamList.Count);

        for (int i = 0; i < ParamList.Count; i++)
            writer.Write(ParamList[i]);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetConfigParams(ref reader);
}