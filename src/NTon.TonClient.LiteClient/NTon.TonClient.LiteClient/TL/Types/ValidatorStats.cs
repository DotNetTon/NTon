using System.Diagnostics.CodeAnalysis;
using NTon.Proofs;
using NTon.TL;
using NTon.TLB.Cells;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.validatorStats " +
    "mode:# " +
    "id:tonNode.blockIdExt " +
    "count:int " +
    "complete:Bool " +
    "state_proof:bytes " +
    "data_proof:bytes " +
    "= liteServer.ValidatorStats"
)]
public record ValidatorStats : TLSchema<ValidatorStats>, ILiteServerResponse
{
    public ValidatorStatsMode Mode { get; init; }
    public required TonNodeBlockIdExt Id { get; init; }
    public int Count { get; init; }
    public bool Complete { get; init; }
    public required MerkleBlockProof StateProof { get; init; }
    public required MerkleShardStateProof DataProof { get; init; }

    /// <inheritdoc/>
    public ValidatorStats() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ValidatorStats(ref TLReader reader)
    {
        Mode = (ValidatorStatsMode)reader.ReadInt32();
        Id = new(ref reader);
        Count = reader.ReadInt32();
        Complete = reader.ReadBool();
        StateProof = new(Cell.FromBoC(reader.ReadTLArray()));
        DataProof = new(Cell.FromBoC(reader.ReadTLArray()));
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            12 +
            Id.GetPayloadSize(false)/* +
            TLArray.GetSize(StateProof.Length) +
            TLArray.GetSize(DataProof.Length)*/;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((uint)Mode);
        writer.WriteSchema(Id, false);
        writer.Write(Count);
        writer.Write(Complete);
        /*.AllocateBytes(StateProof)
        .AllocateBytes(DataProof);*/
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new ValidatorStats(ref reader);
}