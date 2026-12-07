using NTon.TL;

namespace NTon.Adnl.Http.TL;

[TLSchema("http.proxy.capabilities capabilities:long = http.proxy.Capabilities")]
public record HttpProxyCapabilities : TLSchema<HttpProxyCapabilities>, IDeserializableTLSchema
{
    public long Capabilities { get; init; }

    /// <inheritdoc/>
    public HttpProxyCapabilities() { }

    /// <inheritdoc/>
    public HttpProxyCapabilities(ref TLReader reader) => Capabilities = reader.ReadInt64();
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + 8;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(Capabilities);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new HttpProxyCapabilities(ref reader);
}