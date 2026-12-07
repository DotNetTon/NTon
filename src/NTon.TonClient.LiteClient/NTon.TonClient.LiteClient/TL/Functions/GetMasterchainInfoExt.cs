using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

/// <summary>
/// The extended masterchain information request.
/// </summary>
[TLSchema("liteServer.getMasterchainInfoExt mode:# = liteServer.MasterchainInfoExt")]
public record GetMasterchainInfoExt : TLSchema<GetMasterchainInfoExt>, ILiteServerRequest<MasterchainInfoExt>
{
    public MasterchainInfoExtMode Mode { get; init; }

    /// <inheritdoc/>
    public GetMasterchainInfoExt() { }

    /// <inheritdoc/>
    public GetMasterchainInfoExt(ref TLReader reader) => Mode = (MasterchainInfoExtMode)reader.ReadUInt32();
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((uint)Mode);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetMasterchainInfoExt(ref reader);
}