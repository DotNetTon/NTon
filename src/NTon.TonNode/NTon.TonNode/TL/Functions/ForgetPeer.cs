using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.forgetPeer = tonNode.ForgetPeer")]
public record ForgetPeer : TLSchema<ForgetPeer>, IDeserializableTLSchema
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static ForgetPeer Instance { get; } = new();
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}