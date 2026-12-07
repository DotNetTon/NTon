using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("misbehaviour_punishment_config_v1#01 " +
    "default_flat_fine:Grams " +
    "default_proportional_fine:uint32 " +
    "severity_flat_mult:uint16 " +
    "severity_proportional_mult:uint16 " +
    "unpunishable_interval:uint16 " +
    "long_interval:uint16 " +
    "long_flat_mult:uint16 " +
    "long_proportional_mult:uint16 " +
    "medium_interval:uint16 " +
    "medium_flat_mult:uint16 " +
    "medium_proportional_mult:uint16 " +
    "= MisbehaviourPunishmentConfig"
)]
public record MisbehaviourPunishment : TLBSchema, IDeserializableTLBSchema<MisbehaviourPunishment>
{
    public const byte OpCode = 0x5D;

    /// <summary>
    /// This part of the fine does not depend on the stake size.
    /// </summary>
    [JsonPropertyName("default_flat_fine")]
    public Grams DefaultFlatFine { get; init; } = Grams.Zero;

    /// <summary>
    /// This part of the fine is proportional to the validator’s stake size.
    /// </summary>
    [JsonPropertyName("default_proportional_fine")]
    public uint DefaultProportionalFine { get; init; }

    /// <summary>
    /// The multiplier applied to the <see cref="DefaultFlatFine"/> value for significant violations by the validator.
    /// </summary>
    [JsonPropertyName("severity_flat_mult")]
    public ushort SeverityFlatMult { get; init; }

    /// <summary>
    /// The multiplier applied to the <see cref="DefaultProportionalFine"/> value for significant violations by the validator.
    /// </summary>
    [JsonPropertyName("severity_proportional_mult")]
    public ushort SeverityProportionalMult { get; init; }

    /// <summary>
    /// The period during which offenders are not punished to eliminate temporary network problems or other anomalies.
    /// </summary>
    [JsonPropertyName("unpunishable_interval")]
    public ushort UnpunishableInterval { get; init; }

    /// <summary>
    /// A "long" period of time for improper behavior.
    /// </summary>
    [JsonPropertyName("long_interval")]
    public ushort LongInterval { get; init; }

    /// <summary>
    /// A "long" period of multipliers for flat for improper behavior.
    /// </summary>
    [JsonPropertyName("long_flat_mult")]
    public ushort LongFlatMult { get; init; }

    /// <summary>
    /// A "long" period of proportional fines for improper behavior.
    /// </summary>
    [JsonPropertyName("long_proportional_mult")]
    public ushort LongProportionalMult { get; init; }

    /// <summary>
    /// A "medium" period of time for improper behavior.
    /// </summary>
    [JsonPropertyName("medium_interval")]
    public ushort MediumInterval { get; init; }

    /// <summary>
    /// A "medium" period of multipliers for flat for improper behavior.
    /// </summary>
    [JsonPropertyName("medium_flat_mult")]
    public ushort MediumFlatMult { get; init; }

    /// <summary>
    /// A "medium" period of proportional fines for improper behavior.
    /// </summary>
    [JsonPropertyName("medium_proportional_mult")]
    public ushort MediumProportionalMult { get; init; }

    /// <inheritdoc/>
    public MisbehaviourPunishment() { }

    /// <inheritdoc/>
    public MisbehaviourPunishment(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(), ref slice);

        DefaultFlatFine = new(ref slice);
        DefaultProportionalFine = slice.LoadUInt32();
        SeverityFlatMult = slice.LoadUInt16();
        SeverityProportionalMult = slice.LoadUInt16();
        UnpunishableInterval = slice.LoadUInt16();
        LongInterval = slice.LoadUInt16();
        LongFlatMult = slice.LoadUInt16();
        LongProportionalMult = slice.LoadUInt16();
        MediumInterval = slice.LoadUInt16();
        MediumFlatMult = slice.LoadUInt16();
        MediumProportionalMult = slice.LoadUInt16();
    }
    public override int GetPayloadSize() => 184 + DefaultFlatFine.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreSchema(DefaultFlatFine);
        builder.StoreUInt32(DefaultProportionalFine);
        builder.StoreUInt16(SeverityFlatMult);
        builder.StoreUInt16(SeverityProportionalMult);
        builder.StoreUInt16(UnpunishableInterval);
        builder.StoreUInt16(LongInterval);
        builder.StoreUInt16(LongFlatMult);
        builder.StoreUInt16(LongProportionalMult);
        builder.StoreUInt16(MediumInterval);
        builder.StoreUInt16(MediumFlatMult);
        builder.StoreUInt16(MediumProportionalMult);
    }
    public static MisbehaviourPunishment Deserialize(ref CellSlice slice) => new(ref slice);
}