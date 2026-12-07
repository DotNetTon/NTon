using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

/// <summary>
/// The extended masterchain information.
/// </summary>
[TLSchema("liteServer.masterchainInfoExt " +
    "mode:# " +
    "version:int " +
    "capabilities:long " +
    "last:tonNode.blockIdExt " +
    "last_utime:int " +
    "now:int " +
    "state_root_hash:int256 " +
    "init:tonNode.zeroStateIdExt " +
    "= liteServer.MasterchainInfoExt"
)]
public record MasterchainInfoExt : TLSchema<MasterchainInfoExt>, IMasterchainInfo, ILiteServerResponse
{
    public required MasterchainInfoExtMode Mode { get; init; }
    public int Version { get; init; }
    public long Capabilities { get; init; }
    public required TonNodeBlockIdExt Last { get; init; }
    public int LastUtime { get; init; }
    public int Now { get; init; }
    public Hash StateRootHash { get; init; } = Hash.Zero;
    public required ZeroStateIdExt Init { get; init; }

    /// <inheritdoc/>
    public MasterchainInfoExt() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public MasterchainInfoExt(ref TLReader reader)
    {
        Mode = (MasterchainInfoExtMode)reader.ReadUInt32();
        Version = reader.ReadInt32();
        Capabilities = reader.ReadInt64();
        Last = new(ref reader);
        LastUtime = reader.ReadInt32();
        Now = reader.ReadInt32();
        StateRootHash = new(ref reader);
        Init = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Last.GetPayloadSize(false) +
            StateRootHash.GetPayloadSize(false) +
            Init.GetPayloadSize(false) +
            24;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((uint)Mode);
        writer.Write(Version);
        writer.Write(Capabilities);
        writer.WriteSchema(Last, false);
        writer.Write(LastUtime);
        writer.Write(Now);
        writer.WriteSchema(StateRootHash, false);
        writer.WriteSchema(Init, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new MasterchainInfoExt(ref reader);
}