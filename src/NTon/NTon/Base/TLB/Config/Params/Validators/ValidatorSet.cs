using System.Text.Json.Serialization;
using NTon.Base.TLB.HashMaps;
using NTon.TLB;
using NTon.TLB.Json;
using TLBUInt16 = NTon.Base.TLB.Integers.UInt16;

namespace NTon.Base.TLB.Config;

/// <summary>
/// Represents a validator set.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(ValidatorSetV1), "validators")]
[JsonDerivedType(typeof(ValidatorSetV2), "validators_ext")]
public abstract record ValidatorSet : TLBSchema, IDeserializableTLBSchema<ValidatorSet>
{
    /// <summary>
    /// The time period during which these validators are active since.
    /// </summary>
    [JsonPropertyName("utime_since")]
    public uint UTimeSince { get; init; }

    /// <summary>
    /// The time period during which these validators are active until.
    /// </summary>
    [JsonPropertyName("utime_until")]
    public uint UTimeUntil { get; init; }

    /// <summary>
    /// The total number of validators validating the masterchain in the network.
    /// </summary>
    [JsonPropertyName("total")]
    public ushort Total { get; }

    /// <summary>
    /// The number of validators validating the masterchain in the network.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"/>
    [JsonPropertyName("main")]
    public ushort Main
    {
        get;
        init
        {
            if (value < 1 || value > Total)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(Main),
                    value,
                    $"Must be greater than or equal to 1 and less than or equal to '{nameof(Total)}' property."
                );
            }

            field = value;
        }
    } = 1;

    /// <summary>
    /// The total weight of the all validators.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"/>
    [JsonPropertyName("total_weight")]
    public virtual ulong TotalWeight
    {
        get;
        protected init
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 1UL << 61, nameof(TotalWeight));

            field = value;
        }
    }

    /// <summary>
    /// The list of validators.
    /// </summary>
    [JsonPropertyName("list")]
    public IReadOnlyList<ValidatorDescription> List { get; protected init; } = null!;
    protected abstract Hm<TLBUInt16, ValidatorDescription> HashMap
    {
        get;
        init;
    }
    private readonly ulong[] _cumulativeWeights;

    /// <inheritdoc/>
    internal ValidatorSet(IReadOnlyList<ValidatorDescription> validators)
    {
        int totalValidators = validators.Count;
        ulong totalWeight = 0;
        _cumulativeWeights = new ulong[totalValidators];

        for (int i = 0; i < totalValidators; i++)
        {
            ValidatorDescription validator = validators[i];

            _cumulativeWeights[i] = totalWeight;
            HashMap.Add((ushort)i, validator);

            checked
            {
                totalWeight += validator.Weight;
            }
        }

        Total = (ushort)totalValidators;
        TotalWeight = totalWeight;
        List = validators;
    }

    /// <inheritdoc/>
    internal ValidatorSet(ref CellSlice slice) : base(ref slice)
    {
        UTimeSince = slice.LoadUInt32();
        UTimeUntil = slice.LoadUInt32();
        Total = slice.LoadUInt16();
        Main = slice.LoadUInt16();
        _cumulativeWeights = new ulong[Total];
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt32(UTimeSince);
        builder.StoreUInt32(UTimeUntil);
        builder.StoreUInt16(Total);
        builder.StoreUInt16(Main);
    }
    public ValidatorDescription AtWeight(ulong weightPos, out ulong cumulativeWeight)
    {
        int index = _cumulativeWeights.BinarySearch(weightPos);

        if (index < 0)
            index = ~index - 1;

        cumulativeWeight = _cumulativeWeights[index];

        return List[index];
    }
    protected IReadOnlyList<ValidatorDescription> GetValidatorList(ref CellSlice slice, out ulong totalWeight)
    {
        HashMap.Deserialize(ref slice);

        if (HashMap.Count != Total)
        {
            throw new CellSliceException(
                $"The property '{nameof(Total)}' isn't equals to number of validators.",
                ref slice
            );
        }

        int i = 0;
        ValidatorDescription[] validators = new ValidatorDescription[Total];
        totalWeight = 0;

        foreach (KeyValuePair<TLBUInt16, ValidatorDescription> entry in HashMap)
        {
            ValidatorDescription validator = entry.Value;

            if (i != entry.Key.Value)
                throw new CellSliceException("The hashmap keys of the validators are not sequential.", ref slice);

            for (int q = i - 1; q >= 0; q--)
            {
                Hash uniqueKey = validator.PublicKey.PubKey;

                if (uniqueKey.Equals(validators[q].PublicKey.PubKey))
                    throw new CellSliceException($"Found duplicate '{uniqueKey}' in unique list.", ref slice);
            }

            _cumulativeWeights[i] = totalWeight;
            validators[i++] = validator;

            checked
            {
                totalWeight += validator.Weight;
            }
        }

        return validators.AsReadOnly();
    }
    public static ValidatorSet Deserialize(ref CellSlice slice)
    {
        byte opCode = slice.LoadUInt8();

        return opCode switch
        {
            ValidatorSetV1.OpCode => new ValidatorSetV1(ref slice),
            ValidatorSetV2.OpCode => new ValidatorSetV2(ref slice),
            _ => throw OpCodeTLBSchemaExtensions.OpCodeInvalidException(
                [
                    ValidatorSetV1.OpCode,
                    ValidatorSetV2.OpCode
                ],
                opCode,
                ref slice
            )
        };
    }
}