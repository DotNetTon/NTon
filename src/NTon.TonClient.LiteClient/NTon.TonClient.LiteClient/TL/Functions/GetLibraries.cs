using System.Diagnostics.CodeAnalysis;
using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.getLibraries library_list:(vector int256) = liteServer.LibraryResult")]
public record GetLibraries : TLSchema<GetLibraries>, ILiteServerRequest<LibraryResult>
{
    public required IReadOnlyList<Hash> LibraryList { get; init; }

    /// <inheritdoc/>
    public GetLibraries() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public GetLibraries(ref TLReader reader) => LibraryList = reader.ReadSchemas<Hash>().AsReadOnly();
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + ITLSchema.GetPayloadSize(LibraryList, false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchemas(LibraryList, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetLibraries(ref reader);
}