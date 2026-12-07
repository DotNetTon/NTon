using NTon.TL;

namespace NTon.Adnl.Http.TL;

[TLSchema("http.getNextPayloadPart " +
    "id:int256 " +
    "seqno:int " +
    "max_chunk_size:int " +
    "= http.PayloadPart"
)]
public record HttpGetNextPayloadPart : TLSchema<HttpGetNextPayloadPart>, IHttpTLSchema, IDeserializableTLSchema
{
    public Hash Id { get; init; } = Hash.Zero;
    public int SeqNo { get; init; }
    public int MaxChunkSize { get; init; }

    /// <inheritdoc/>
    public HttpGetNextPayloadPart() { }

    /// <inheritdoc/>
    public HttpGetNextPayloadPart(ref TLReader reader)
    {
        Id = new(ref reader);
        SeqNo = reader.ReadInt32();
        MaxChunkSize = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Id.GetPayloadSize(false) + 8;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.Write(SeqNo);
        writer.Write(MaxChunkSize);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new HttpGetNextPayloadPart(ref reader);
}