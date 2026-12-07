using System.Diagnostics.CodeAnalysis;
using NTon.Proofs;
using NTon.TL;
using NTon.TLB.Cells;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.configInfo " +
    "mode:# " +
    "id:tonNode.blockIdExt " +
    "state_proof:bytes " +
    "config_proof:bytes " +
    "= liteServer.ConfigInfo"
)]
public record ConfigInfo : TLSchema<ConfigInfo>, ILiteServerResponse
{
    public ConfigInfoMode Mode { get; init; }
    public required TonNodeBlockIdExt Id { get; init; }
    public required MerkleBlockProof StateProof { get; init; }
    public required MerkleShardStateProof ConfigProof { get; init; }

    /// <inheritdoc/>
    public ConfigInfo() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ConfigInfo(ref TLReader reader)
    {
        Mode = (ConfigInfoMode)reader.ReadInt32();
        Id = new(ref reader);
        StateProof = new(Cell.FromBoC(reader.ReadTLArray()));
        ConfigProof = new(Cell.FromBoC(reader.ReadTLArray()));
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            4 +
            Id.GetPayloadSize(false)/* +
            TLArray.GetSize(StateProof.Length) +
            TLArray.GetSize(ConfigProof.Length)*/;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((uint)Mode);
        writer.WriteSchema(Id, false);
        /*.AllocateBytes(StateProof)
        .AllocateBytes(ConfigProof)*/
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new ConfigInfo(ref reader);
}