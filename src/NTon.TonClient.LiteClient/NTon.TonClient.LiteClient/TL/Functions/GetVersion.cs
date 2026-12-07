using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.getVersion = liteServer.Version")]
public record GetVersion : TLSchema<GetVersion>, ILiteServerRequest<LiteServerVersion>
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static GetVersion Instance { get; } = new();
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}