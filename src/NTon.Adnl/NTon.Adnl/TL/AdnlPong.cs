namespace NTon.Adnl.TL;

[TLSchema("adnl.pong value:long = adnl.Pong")]
public record AdnlPong : PingPong<AdnlPong>, IDeserializableTLSchema
{
    /// <inheritdoc/>
    public AdnlPong() { }

    /// <inheritdoc/>
    public AdnlPong(long id) : base(id) { }

    /// <inheritdoc/>
    public AdnlPong(ref TLReader reader) : base(ref reader) { }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new AdnlPong(ref reader);
    public static AdnlPong CreateFromPing(AdnlPing ping) => new(ping.Id);
}