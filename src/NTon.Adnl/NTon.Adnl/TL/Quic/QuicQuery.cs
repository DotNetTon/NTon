using System.Diagnostics.CodeAnalysis;
using NTon.TL.Lazy;

namespace NTon.Adnl.TL;

[TLSchema("quic.query data:bytes = quic.Request")]
public record QuicQuery : TLSchema<QuicQuery>, IAdnlQuic
{
    public required LazyTLSchema Data { get; init; }

    /// <inheritdoc/>
    public QuicQuery() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public QuicQuery(ref TLReader reader) => Data = new(ref reader);
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + Data.PayloadSize;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        Data.Serialize(ref writer);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new QuicQuery(ref reader);
}