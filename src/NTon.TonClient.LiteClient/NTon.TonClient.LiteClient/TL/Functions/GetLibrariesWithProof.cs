using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.getLibrariesWithProof " +
    "id:tonNode.blockIdExt " +
    "mode:# " +
    "library_list:(vector int256) " +
    "= liteServer.LibraryResultWithProof"
)]
public record GetLibrariesWithProof : TLSchema<GetLibrariesWithProof>, ILiteServerRequest<LibraryResultWithProof>
{
    public required TonNodeBlockIdExt Id { get; init; }
    public LibraryWithProofMode Mode { get; init; }
    public required IReadOnlyList<Hash> LibraryList { get; init; }

    /// <inheritdoc/>
    public GetLibrariesWithProof() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public GetLibrariesWithProof(ref TLReader reader)
    {
        Id = new(ref reader);
        Mode = (LibraryWithProofMode)reader.ReadUInt32();
        LibraryList = reader.ReadSchemas<Hash>().AsReadOnly();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Id.GetPayloadSize(false) +
            4 +
            ITLSchema.GetPayloadSize(LibraryList, false);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.Write((uint)Mode);
        writer.WriteSchemas(LibraryList, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetLibrariesWithProof(ref reader);
}