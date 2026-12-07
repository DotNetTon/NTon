using System.Text;
using NTon.TL;

namespace NTon.Adnl.Http.TL;

[TLSchema("http.header name:string value:string = http.Header")]
public record HttpHeader : TLSchema<HttpHeader>, IDeserializableTLSchema
{
    public string Name { get; init; } = string.Empty;
    public string Value { get; init; } = string.Empty;

    private static readonly Encoding Encoding = Encoding.ASCII;

    /// <inheritdoc/>
    public HttpHeader() { }

    /// <inheritdoc/>
    public HttpHeader(ref TLReader reader)
    {
        Name = reader.ReadString(Encoding);
        Value = reader.ReadString(Encoding);
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + TLArray.GetSize(Name.Length) + TLArray.GetSize(Value.Length);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(Name, Encoding);
        writer.Write(Value, Encoding);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new HttpHeader(ref reader);
}