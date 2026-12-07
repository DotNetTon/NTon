using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.getCapabilities = tonNode.Capabilities")]
public record GetCapabilities : TLSchema<GetCapabilities>, ITonNodeTLSchema, IDeserializableTLSchema
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static GetCapabilities Instance { get; } = new();
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}