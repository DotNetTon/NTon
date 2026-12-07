using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

/// <summary>
/// Represents a Lite server query <see cref="LiteQuery.Prefix">prefix</see>.
/// </summary>
[TLSchema("liteServer.queryPrefix = Object")]
public record QueryPrefix : TLSchema<QueryPrefix>, IDeserializableTLSchema, IQueryPrefix
{
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => new QueryPrefix();
}