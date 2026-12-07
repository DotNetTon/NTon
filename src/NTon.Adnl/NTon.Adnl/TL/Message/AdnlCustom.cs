using System.Diagnostics.CodeAnalysis;
using NTon.TL.Lazy;

namespace NTon.Adnl.TL;

[TLSchema("adnl.message.custom data:bytes = adnl.Message")]
public record AdnlCustom : TLSchema<AdnlCustom>, IAdnlMessage
{
    public required LazyTLSchema Data { get; init; }

    /// <inheritdoc/>
    public AdnlCustom() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public AdnlCustom(ref TLReader reader) => Data = new(ref reader);
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + Data.PayloadSize;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        Data.Serialize(ref writer);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new AdnlCustom(ref reader);
}