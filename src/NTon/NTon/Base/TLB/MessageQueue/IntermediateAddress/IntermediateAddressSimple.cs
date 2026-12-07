using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("interm_addr_simple$10 workchain_id:int8 addr_pfx:uint64 = IntermediateAddress")]
public record IntermediateAddressSimple : IntermediateAddress
{
    internal const byte OpCode = 0b10;

    [JsonPropertyName("workchain_id")]
    public sbyte WorkchainId { get; init; }

    [JsonPropertyName("addr_pfx")]
    public ulong AddrPrefix { get; init; }

    /// <inheritdoc/>
    public IntermediateAddressSimple() { }

    /// <inheritdoc/>
    internal IntermediateAddressSimple(ref CellSlice slice) : base(ref slice)
    {
        WorkchainId = slice.LoadInt8();
        AddrPrefix = slice.LoadUInt64();
    }
    public override int GetPayloadSize() => 76;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 2); // interm_addr_simple$10
        builder.StoreInt8(WorkchainId);
        builder.StoreUInt64(AddrPrefix);
    }
}