using System.Diagnostics.CodeAnalysis;
using System.Text;
using NTon.TL;

namespace NTon.Adnl.Http.TL;

[TLSchema("http.response " +
    "http_version:string " +
    "status_code:int " +
    "reason:string " +
    "headers:(vector http.header) " +
    "no_payload:Bool " +
    "= http.Response"
)]
public record HttpResponse : TLSchema<HttpResponse>, IDeserializableTLSchema
{
    public string HttpVersion { get; init; } = string.Empty;
    public int StatusCode { get; init; }
    public string Reason { get; init; } = string.Empty;
    public required IReadOnlyList<HttpHeader> Headers { get; init; }
    public bool NoPayload { get; init; }

    private static readonly Encoding Encoding = Encoding.ASCII;

    /// <inheritdoc/>
    public HttpResponse() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public HttpResponse(ref TLReader reader)
    {
        HttpVersion = reader.ReadString(Encoding);
        StatusCode = reader.ReadInt32();
        Reason = reader.ReadString(Encoding);
        Headers = reader.ReadSchemas<HttpHeader>().AsReadOnly();
        NoPayload = reader.ReadBool();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            TLArray.GetSize(HttpVersion.Length) +
            TLArray.GetSize(Reason.Length) +
            ITLSchema.GetPayloadSize(Headers, true) +
            8;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(HttpVersion, Encoding);
        writer.Write(StatusCode);
        writer.Write(Reason, Encoding);
        writer.WriteSchemas(Headers, true);
        writer.Write(NoPayload);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new HttpResponse(ref reader);
}