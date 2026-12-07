using System.Diagnostics.CodeAnalysis;
using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.libraryResult result:(vector liteServer.libraryEntry) = liteServer.LibraryResult")]
public record LibraryResult : TLSchema<LibraryResult>, ILiteServerResponse
{
    public required IReadOnlyList<LibraryEntry> Result { get; init; }

    /// <inheritdoc/>
    public LibraryResult() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public LibraryResult(ref TLReader reader) => Result = reader.ReadSchemas<LibraryEntry>().AsReadOnly();
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + ITLSchema.GetPayloadSize(Result, false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchemas(Result, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new LibraryResult(ref reader);
}