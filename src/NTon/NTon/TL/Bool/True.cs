namespace NTon.TL.Bool;

[TLSchema("boolTrue = Bool")]
public record True : TLSchema<True>, ITLBoolValue
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static True Instance { get; } = new();
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}