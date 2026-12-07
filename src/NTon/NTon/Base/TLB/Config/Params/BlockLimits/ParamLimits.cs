using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("param_limits#c3 " +
    "underload:# " +
    "soft_limit:# { underload <= soft_limit } " +
    "hard_limit:# { soft_limit <= hard_limit } " +
    "= ParamLimits"
)]
public record ParamLimits : TLBSchema, IDeserializableTLBSchema<ParamLimits>
{
    public const byte OpCode = 0xC3;

    /// <summary>
    /// Underload is a state when the shard realizes that there is no load and is inclined to merge if a neighboring shard is willing.
    /// </summary>
    [JsonPropertyName("underload")]
    public uint Underload
    {
        get;
        init
        {
            if (value > SoftLimit)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(Underload),
                    value,
                    $"Must be less than or equal to '{nameof(SoftLimit)}' property."
                );
            }

            field = value;
        }
    } = uint.MaxValue;

    /// <summary>
    /// Soft limit - when this limit is reached, internal messages stop being processed.
    /// </summary>
    [JsonPropertyName("soft_limit")]
    public uint SoftLimit
    {
        get;
        init
        {
            if (value < Underload)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(SoftLimit),
                    value,
                    $"Must be greater than or equal to '{nameof(Underload)}' property."
                );
            }

            field = value;
        }
    } = uint.MaxValue;

    /// <summary>
    /// Hard limit - this is the absolute maximum size.
    /// </summary>
    [JsonPropertyName("hard_limit")]
    public uint HardLimit
    {
        get;
        init
        {
            if (value < SoftLimit)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(HardLimit),
                    value,
                    $"Must be greater than or equal to '{nameof(SoftLimit)}' property."
                );
            }

            field = value;
        }
    } = uint.MaxValue;

    /// <inheritdoc/>
    public ParamLimits() { }

    /// <inheritdoc/>
    public ParamLimits(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(), ref slice);

        Underload = slice.LoadUInt32();
        SoftLimit = slice.LoadUInt32();
        HardLimit = slice.LoadUInt32();
    }
    public override int GetPayloadSize() => 104;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreUInt32(Underload);
        builder.StoreUInt32(SoftLimit);
        builder.StoreUInt32(HardLimit);
    }
    public static ParamLimits Deserialize(ref CellSlice slice) => new(ref slice);
}