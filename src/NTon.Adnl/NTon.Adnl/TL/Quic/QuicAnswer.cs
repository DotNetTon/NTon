using System.Diagnostics.CodeAnalysis;
using NTon.TL.Lazy;

namespace NTon.Adnl.TL;

[TLSchema("quic.answer data:bytes = quic.Response")]
public record QuicAnswer : TLSchema<QuicAnswer>, IAdnlQuic
{
    public required LazyTLSchema Data { get; init; }

    /// <inheritdoc/>
    public QuicAnswer() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public QuicAnswer(ref TLReader reader) => Data = new(ref reader);
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + Data.PayloadSize;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        Data.Serialize(ref writer);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new QuicAnswer(ref reader);
}