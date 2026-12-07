using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TL.Lazy;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.libraryEntry hash:int256 data:bytes = liteServer.LibraryEntry")]
public record LibraryEntry : TLSchema<LibraryEntry>, IDeserializableTLSchema
{
    public Hash Hash { get; init; } = Hash.Zero;
    public required LazyTLCell Data { get; init; }

    /// <inheritdoc/>
    public LibraryEntry() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public LibraryEntry(ref TLReader reader)
    {
        Hash = new(ref reader);
        Data = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Hash.GetPayloadSize(false) + Data.PayloadSize;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Hash, false);
        Data.Serialize(ref writer);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new LibraryEntry(ref reader);
}