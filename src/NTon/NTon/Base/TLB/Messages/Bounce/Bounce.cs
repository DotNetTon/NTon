using NTon.TLB;

namespace NTon.Base.TLB.Messages;

/// <summary>
/// The bounce message data.
/// </summary>
/// <seealso href="https://docs.ton.org/v3/documentation/smart-contracts/message-management/non-bounceable-messages"/>
[TLBSchema(0xFFFFFFFF, "bounce_body#ffffffff original_body:(#<= 256)")]
public record Bounce : OpCodeTLBSchema<Bounce>, IDeserializableTLBSchema<Bounce>
{
    /// <summary>
    /// The maximum size of the <see cref="Payload"/> in bits.
    /// </summary>
    public const int MaxPayloadSize = 256;
    public ReadOnlyMemory<byte> Payload { get; init; }

    private readonly int _payloadSize;

    /// <inheritdoc/>
    public Bounce() { }

    /// <inheritdoc/>
    public Bounce(ref CellSlice slice) : base(ref slice)
    {
        _payloadSize = Math.Min(MaxPayloadSize, slice.BitsAvailable);
        Payload = _payloadSize > 0
            ? slice.LoadBitsAsBytes(_payloadSize).ToArray()
            : ReadOnlyMemory<byte>.Empty;
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);

        if (_payloadSize > 0)
            builder.StoreBytes(Payload.Span, _payloadSize);
    }
    public static Bounce Deserialize(ref CellSlice slice) => new(ref slice);
}