using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <inheritdoc cref="CatchainConfig"/>
[TLBSchema("_ CatchainConfig = ConfigParam 28")]
public record ConfigCatchain : TLBSchema, IConfigParam, IDeserializableTLBSchema<ConfigCatchain>
{
    public static int Key => 28;
    public required CatchainConfig Value { get; init; }

    /// <inheritdoc/>
    public ConfigCatchain() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ConfigCatchain(ref CellSlice slice) : base(ref slice) => Value = slice.Load<CatchainConfig>();
    public override int GetPayloadSize() => Value.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder) => builder.StoreSchema(Value);
    public static ConfigCatchain Deserialize(ref CellSlice slice) => new(ref slice);
}