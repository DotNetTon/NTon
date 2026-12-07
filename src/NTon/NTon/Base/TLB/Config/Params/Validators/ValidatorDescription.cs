using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Crypto;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.Config;

/// <summary>
/// Represents a validator description.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(ValidatorDescriptionV1), "validator")]
[JsonDerivedType(typeof(ValidatorDescriptionV2), "validator_addr")]
public abstract record ValidatorDescription : TLBSchema, IDeserializableTLBSchema<ValidatorDescription>
{
    /// <summary>
    /// The public key of a validator.
    /// </summary>
    [JsonPropertyName("public_key")]
    public required SigPubKey PublicKey { get; init; }

    /// <summary>
    /// <para>The weight of a validator.</para>
    /// <para>Cannot be zero.</para>
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"/>
    [JsonPropertyName("weight")]
    public ulong Weight
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfZero(value, nameof(Weight));

            field = value;
        }
    }

    /// <summary>
    /// The ADNL address of a validator.
    /// </summary>
    [JsonPropertyName("adnl_addr")]
    public virtual Hash AdnlAddress { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    internal ValidatorDescription() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal ValidatorDescription(ref CellSlice slice) : base(ref slice)
    {
        PublicKey = new(ref slice);
        Weight = slice.LoadUInt64();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(PublicKey);
        builder.StoreUInt64(Weight);
    }
    public static ValidatorDescription Deserialize(ref CellSlice slice)
    {
        byte opCode = slice.LoadUInt8();

        return opCode switch
        {
            ValidatorDescriptionV1.OpCode => new ValidatorDescriptionV1(ref slice),
            ValidatorDescriptionV2.OpCode => new ValidatorDescriptionV2(ref slice),
            _ => throw OpCodeTLBSchemaExtensions.OpCodeInvalidException(
                [
                    ValidatorDescriptionV1.OpCode,
                    ValidatorDescriptionV2.OpCode
                ],
                opCode,
                ref slice
            )
        };
    }
}