using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TL.Lazy;

namespace NTon.Adnl.RLDP.TL;

[TLSchema("rldp.message id:int256 data:bytes = rldp.Message")]
public record RldpMessage : TLSchema<RldpMessage>, IRldpTLSchema, IDeserializableTLSchema
{
    public Hash Id { get; init; } = Hash.Zero;

    /// <summary>
    /// The data of the message.
    /// </summary>
    public required LazyTLSchema Data { get; init; }

    /// <inheritdoc/>
    public RldpMessage() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public RldpMessage(ref TLReader reader)
    {
        Id = new(ref reader);
        Data = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Id.GetPayloadSize(false) + Data.PayloadSize;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        Data.Serialize(ref writer);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new RldpQuery(ref reader);
}