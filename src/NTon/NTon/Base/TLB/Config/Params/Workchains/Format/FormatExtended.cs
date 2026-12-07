using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("wfmt_ext#0 " +
    "min_addr_len:(## 12) " +
    "max_addr_len:(## 12) " +
    "addr_len_step:(## 12) " +
    "{ min_addr_len >= 64 } " +
    "{ min_addr_len <= max_addr_len } " +
    "{ max_addr_len <= 1023 } " +
    "{ addr_len_step <= 1023 } " +
    "workchain_type_id:(## 32) { workchain_type_id >= 1 } " +
    "= WorkchainFormat 0"
)]
public record FormatExtended : WorkchainFormat
{
    internal const byte OpCode = 0x0;

    [JsonPropertyName("min_addr_len")]
    public ushort MinAddrLen
    {
        get;
        init
        {
            if (value < 64)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(MinAddrLen),
                    value,
                    $"Must be greater or equal to 64 and less than or equal to {nameof(MaxAddrLen)}."
                );
            }

            field = value;
        }
    } = 64;

    [JsonPropertyName("max_addr_len")]
    public ushort MaxAddrLen
    {
        get;
        init
        {
            if (value > 1023 || value < MinAddrLen)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(MaxAddrLen),
                    value,
                    $"Must be less or equal to 1023 or {nameof(MinAddrLen)}."
                );
            }

            field = value;
        }
    } = 1023;

    [JsonPropertyName("addr_len_step")]
    public ushort AddrLenStep
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 1023, nameof(AddrLenStep));

            field = value;
        }
    } = 1023;

    [JsonPropertyName("workchain_type_id")]
    public uint WorkchainTypeId
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, 1U, nameof(WorkchainTypeId));

            field = value;
        }
    }

    /// <inheritdoc/>
    public FormatExtended() { }

    /// <inheritdoc/>
    internal FormatExtended(ref CellSlice slice) : base(ref slice)
    {
        MinAddrLen = slice.LoadUInt16(12);
        MaxAddrLen = slice.LoadUInt16(12);
        AddrLenStep = slice.LoadUInt16(12);
        WorkchainTypeId = slice.LoadUInt32();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 4);
        builder.StoreUInt16(MinAddrLen, 12);
        builder.StoreUInt16(MaxAddrLen, 12);
        builder.StoreUInt16(AddrLenStep, 12);
        builder.StoreUInt32(WorkchainTypeId);
    }
}