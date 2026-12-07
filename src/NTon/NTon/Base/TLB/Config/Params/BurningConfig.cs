using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("_ BurningConfig = ConfigParam 5")]
[TLBSchema("burning_config#01 " +
    "blackhole_addr:(Maybe bits256) " +
    "fee_burn_num:# " +
    "fee_burn_denom:# { fee_burn_num <= fee_burn_denom } { fee_burn_denom >= 1 } " +
    "= BurningConfig"
)]
public record BurningConfig : TLBSchema, IConfigParam, IDeserializableTLBSchema<BurningConfig>
{
    internal const byte OpCode = 0x01;
    public static int Key => 5;
    public static BurningConfig Default { get; } = new();

    [JsonPropertyName("blackhole_addr")]
    public Address? BlackholeAddress { get; init; }

    [JsonPropertyName("fee_burn_num")]
    public uint FeeBurnNum { get; init; }

    [JsonPropertyName("fee_burn_denom")]
    public uint FeeBurnDenom
    {
        get;
        init
        {
            if (value < 1 || value < FeeBurnNum)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(FeeBurnDenom),
                    value,
                    $"Must be greater or equal to 1 and greater or equal to '{nameof(FeeBurnNum)}' property."
                );
            }

            field = value;
        }
    } = 1;

    /// <inheritdoc/>
    public BurningConfig() { }

    /// <inheritdoc/>
    public BurningConfig(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(), ref slice);

        Hash? blackholeAddressHash = slice.LoadMaybe<Hash>();

        if (blackholeAddressHash is not null)
            BlackholeAddress = new Address(blackholeAddressHash, Workchain.Masterchain);

        FeeBurnNum = slice.LoadUInt32();
        FeeBurnDenom = slice.LoadUInt32();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreMaybe(BlackholeAddress?.Hash);
        builder.StoreUInt32(FeeBurnNum);
        builder.StoreUInt32(FeeBurnDenom);
    }
    public static BurningConfig Deserialize(ref CellSlice slice) => new(ref slice);
}