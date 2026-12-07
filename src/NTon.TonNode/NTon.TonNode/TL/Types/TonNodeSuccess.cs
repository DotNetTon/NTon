using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.success = tonNode.Success")]
public record TonNodeSuccess : TLSchema<TonNodeSuccess>, IDeserializableTLSchema
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static TonNodeSuccess Instance { get; } = new();
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}