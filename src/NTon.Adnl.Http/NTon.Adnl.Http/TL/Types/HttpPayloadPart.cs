using System.Diagnostics.CodeAnalysis;
using NTon.TL;

namespace NTon.Adnl.Http.TL;

[TLSchema("http.payloadPart data:bytes trailer:(vector http.header) last:Bool = http.PayloadPart")]
public record HttpPayloadPart : TLSchema<HttpPayloadPart>, IDeserializableTLSchema
{
    public ByteArray Data { get; init; } = ByteArray.Empty;
    public required IReadOnlyList<HttpHeader> Headers { get; init; }
    public bool Last { get; init; }

    /// <inheritdoc/>
    public HttpPayloadPart() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public HttpPayloadPart(ref TLReader reader)
    {
        Data = new(ref reader);
        Headers = reader.ReadSchemas<HttpHeader>().AsReadOnly();
        Last = reader.ReadBool();
    }

    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Data.GetPayloadSize(false) +
            ITLSchema.GetPayloadSize(Headers, true) +
            4;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Data, false);
        writer.WriteSchemas(Headers, true);
        writer.Write(Last);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new HttpPayloadPart(ref reader);
}