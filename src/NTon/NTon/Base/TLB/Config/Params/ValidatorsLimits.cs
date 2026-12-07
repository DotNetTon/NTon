using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter represents the limits on the number of validators in the TON Blockchain.
/// It is directly used by the Elector smart contract.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-16-validators-limits"/>
[TLBSchema("_ " +
    "max_validators:(## 16) " +
    "max_main_validators:(## 16) " +
    "min_validators:(## 16) " +
    "{ max_validators >= max_main_validators } " +
    "{ max_main_validators >= min_validators } " +
    "{ min_validators >= 1 } " +
    "= ConfigParam 16"
)]
public record ValidatorsLimits : TLBSchema, IConfigParam, IDeserializableTLBSchema<ValidatorsLimits>
{
    public static int Key => 16;

    /// <summary>
    /// The maximum number of validators that can participate in the network operation at any given time.
    /// </summary>
    [JsonPropertyName("max_validators")]
    public ushort MaxValidators
    {
        get;
        init
        {
            if (value < MaxMainValidators)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(MaxValidators),
                    value,
                    $"Must be greater or equal to '{nameof(MaxMainValidators)}' property."
                );
            }

            field = value;
        }
    } = 1;

    /// <summary>
    /// The maximum number of masterchain validators.
    /// </summary>
    [JsonPropertyName("max_main_validators")]
    public ushort MaxMainValidators
    {
        get;
        init
        {
            if (value < MinValidators)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(MaxMainValidators),
                    value,
                    $"Must be greater or equal to '{nameof(MinValidators)}' property."
                );
            }

            field = value;
        }
    } = 1;

    /// <summary>
    /// The minimum number of validators that must support the network operation.
    /// </summary>
    [JsonPropertyName("min_validators")]
    public ushort MinValidators
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, 1, nameof(MinValidators));

            field = value;
        }
    } = 1;

    /// <inheritdoc/>
    public ValidatorsLimits() { }

    /// <inheritdoc/>
    public ValidatorsLimits(ref CellSlice slice) : base(ref slice)
    {
        MaxValidators = slice.LoadUInt16();
        MaxMainValidators = slice.LoadUInt16();
        MinValidators = slice.LoadUInt16();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt16(MaxValidators);
        builder.StoreUInt16(MaxMainValidators);
        builder.StoreUInt16(MinValidators);
    }
    public static ValidatorsLimits Deserialize(ref CellSlice slice) => new(ref slice);
}