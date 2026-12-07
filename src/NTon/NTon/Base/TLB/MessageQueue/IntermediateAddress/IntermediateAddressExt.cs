using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("interm_addr_ext$11 workchain_id:int32 addr_pfx:uint64 = IntermediateAddress")]
public record IntermediateAddressExt : IntermediateAddress
{
    internal const byte OpCode = 0b10;

    [JsonPropertyName("workchain_id")]
    public Workchain WorkchainId { get; init; }

    [JsonPropertyName("addr_pfx")]
    public ulong AddrPrefix { get; init; }

    /// <inheritdoc/>
    public IntermediateAddressExt() { }

    /// <inheritdoc/>
    internal IntermediateAddressExt(ref CellSlice slice)
    {
        WorkchainId = (Workchain)slice.LoadInt32();
        AddrPrefix = slice.LoadUInt64();
    }
    public override int GetPayloadSize() => 98;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 2); // interm_addr_ext$11
        builder.StoreInt32((int)WorkchainId);
        builder.StoreUInt64(AddrPrefix);
    }
}