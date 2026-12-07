using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.getTime = liteServer.CurrentTime")]
public record GetTime : TLSchema<GetTime>, ILiteServerRequest<CurrentTime>
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static GetTime Instance { get; } = new();
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}