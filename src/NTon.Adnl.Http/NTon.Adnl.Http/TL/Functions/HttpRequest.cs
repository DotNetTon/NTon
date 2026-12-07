using System.Diagnostics.CodeAnalysis;
using System.Text;
using NTon.TL;

namespace NTon.Adnl.Http.TL;

[TLSchema("http.request " +
    "id:int256 " +
    "method:string " +
    "url:string " +
    "http_version:string " +
    "headers:(vector http.header) " +
    "= http.Response"
)]
public record HttpRequest : TLSchema<HttpRequest>, IHttpTLSchema, IDeserializableTLSchema
{
    public Hash Id { get; init; } = Hash.Zero;
    public string Method { get; init; } = string.Empty;
    public string Url { get; init; } = string.Empty;
    public string HttpVersion { get; init; } = string.Empty;
    public required IReadOnlyList<HttpHeader> Headers { get; init; }

    private static readonly Encoding Encoding = Encoding.ASCII;

    /// <inheritdoc/>
    public HttpRequest() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public HttpRequest(ref TLReader reader)
    {
        Id = new(ref reader);
        Method = reader.ReadString(Encoding);
        Url = reader.ReadString(Encoding);
        HttpVersion = reader.ReadString(Encoding);
        Headers = reader.ReadSchemas<HttpHeader>().AsReadOnly();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Id.GetPayloadSize(false) +
            TLArray.GetSize(Method.Length) +
            TLArray.GetSize(Url.Length) +
            TLArray.GetSize(HttpVersion.Length) +
            ITLSchema.GetPayloadSize(Headers, false);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.Write(Method, Encoding);
        writer.Write(Url, Encoding);
        writer.Write(HttpVersion, Encoding);
        writer.WriteSchemas(Headers, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new HttpRequest(ref reader);
}