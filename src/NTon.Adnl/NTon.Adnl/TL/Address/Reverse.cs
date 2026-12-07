namespace NTon.Adnl.TL;

[TLSchema("adnl.address.reverse = adnl.Address")]
public record Reverse : TLSchema<Reverse>, IAdnlAddress
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static Reverse Instance { get; } = new();
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}