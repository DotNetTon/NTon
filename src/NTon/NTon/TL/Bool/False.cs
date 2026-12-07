namespace NTon.TL.Bool;

[TLSchema("boolFalse = Bool")]
public record False : TLSchema<False>, ITLBoolValue
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static False Instance { get; } = new();
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}