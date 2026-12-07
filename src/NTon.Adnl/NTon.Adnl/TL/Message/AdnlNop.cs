namespace NTon.Adnl.TL;

[TLSchema("adnl.message.nop = adnl.Message")]
public record AdnlNop : TLSchema<AdnlNop>, IAdnlMessage
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static AdnlNop Instance { get; } = new();
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}