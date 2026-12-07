using System.Diagnostics.CodeAnalysis;
using NTon.Proofs;
using NTon.TL;
using NTon.TLB.Cells;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.libraryResultWithProof " +
    "id:tonNode.blockIdExt " +
    "mode:# " +
    "result:(vector liteServer.libraryEntry) " +
    "state_proof:bytes " +
    "data_proof:bytes " +
    "= liteServer.LibraryResultWithProof"
)]
public record LibraryResultWithProof : TLSchema<LibraryResultWithProof>, ILiteServerResponse
{
    public required TonNodeBlockIdExt Id { get; init; }
    public required LibraryWithProofMode Mode { get; init; }
    public required IReadOnlyList<LibraryEntry> Result { get; init; }
    public required MerkleBlockProof StateProof { get; init; }
    public required MerkleShardStateProof DataProof { get; init; }

    /// <inheritdoc/>
    public LibraryResultWithProof() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public LibraryResultWithProof(ref TLReader reader)
    {
        Id = new(ref reader);
        Mode = (LibraryWithProofMode)reader.ReadUInt32();
        Result = reader.ReadSchemas<LibraryEntry>().AsReadOnly();
        StateProof = new(Cell.FromBoC(reader.ReadTLArray()));
        DataProof = new(Cell.FromBoC(reader.ReadTLArray()));
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Id.GetPayloadSize(false) +
            4 +
            ITLSchema.GetPayloadSize(Result, false)/* +
            TLArray.GetSize(StateProof.Length) +
            TLArray.GetSize(DataProof.Length)*/;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.Write((uint)Mode);
        writer.WriteSchemas(Result, false);
        /*.AllocateBytes(StateProof)
        .AllocateBytes(DataProof)*/
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new LibraryResultWithProof(ref reader);
}