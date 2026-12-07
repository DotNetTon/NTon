using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

/// <summary>
/// The masterchain information.
/// </summary>
[TLSchema("liteServer.masterchainInfo " +
    "last:tonNode.blockIdExt " +
    "state_root_hash:int256 " +
    "init:tonNode.zeroStateIdExt " +
    "= liteServer.MasterchainInfo"
)]
public record MasterchainInfo : TLSchema<MasterchainInfo>, IMasterchainInfo, ILiteServerResponse
{
    public required TonNodeBlockIdExt Last { get; init; }
    public Hash StateRootHash { get; init; } = Hash.Zero;
    public required ZeroStateIdExt Init { get; init; }

    /// <inheritdoc/>
    public MasterchainInfo() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public MasterchainInfo(ref TLReader reader)
    {
        Last = new(ref reader);
        StateRootHash = new(ref reader);
        Init = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Last.GetPayloadSize(false) +
            StateRootHash.GetPayloadSize(false) +
            Init.GetPayloadSize(false);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Last, false);
        writer.WriteSchema(StateRootHash, false);
        writer.WriteSchema(Init, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new MasterchainInfo(ref reader);
}