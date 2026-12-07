using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("interm_addr_regular$0 use_dest_bits:(#<= 96) = IntermediateAddress")]
public record IntermediateAddressRegular : IntermediateAddress
{
    [JsonPropertyName("use_dest_bits")]
    public byte UseDestBits
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 96, nameof(UseDestBits));

            field = value;
        }
    }

    /// <inheritdoc/>
    public IntermediateAddressRegular() { }

    /// <inheritdoc/>
    internal IntermediateAddressRegular(ref CellSlice slice) : base(ref slice) => UseDestBits = slice.LoadUInt8(7);
    public override int GetPayloadSize() => 8;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreBit(false); // interm_addr_regular$0
        builder.StoreUInt8(UseDestBits, 7);
    }
}