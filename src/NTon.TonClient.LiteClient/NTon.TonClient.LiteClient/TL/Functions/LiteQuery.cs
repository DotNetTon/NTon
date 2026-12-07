using System.Diagnostics.CodeAnalysis;
using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

/// <summary>
/// Represents a Lite server query.
/// </summary>
[TLSchema("liteServer.query data:bytes = Object")]
public record LiteQuery : TLSchema<LiteQuery>, IDeserializableTLSchema
{
    /// <inheritdoc cref="IQueryPrefix"/>
    public IQueryPrefix? Prefix { get; init; }

    /// <summary>
    /// The data of the query.
    /// </summary>
    public required ITLSchema Data { get; init; }

    /// <inheritdoc/>
    public LiteQuery() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public LiteQuery(ref TLReader reader)
    {
        throw new NotImplementedException(nameof(LiteQuery));
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            TLArray.GetSize(
                ITLSchema.GetPayloadSize(Prefix, true) +
                Data.GetPayloadSize(true)
            );
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);

        TLWriter innerWriter;

        if (Prefix is not null)
        {
            innerWriter = writer.TLArrayAsWriter(Prefix.GetPayloadSize(true) + Data.GetPayloadSize(true));
            innerWriter.WriteSchema(Prefix, true);
        }
        else
        {
            innerWriter = writer.TLArrayAsWriter(Data.GetPayloadSize(true));
        }

        innerWriter.WriteSchema(Data, true);
        innerWriter.EndWrite();
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new LiteQuery(ref reader);
}