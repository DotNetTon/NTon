using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter configures <see href="https://github.com/ton-blockchain/simplex-docs/blob/main/Simplex.md">Catchain 2.0</see> —
/// the Simplex-based consensus protocol that succeeds the original Catchain.
/// The settings are optional and can be supplied independently for each chain.
/// Block-size limits are not duplicated here: the node continues to read <see cref="ConsensusConfig.MaxBlockBytes"/> and
/// <see cref="ConsensusConfig.MaxCollatedBytes"/> from <see cref="ConfigConsensus"/>.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-30-consensus-extension"/>
[TLBSchema("_ NewConsensusConfigAll = ConfigParam 30")]
public record ConfigSimplex : TLBSchema, IConfigParam, IDeserializableTLBSchema<ConfigSimplex>
{
    public static int Key => 30;
    public static ConfigSimplex Default { get; } = new() { Value = new() };
    public required SimplexConfigAll Value { get; init; }

    /// <inheritdoc/>
    public ConfigSimplex() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ConfigSimplex(ref CellSlice slice) : base(ref slice) => Value = new(ref slice);
    public override int GetPayloadSize() => Value.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder) => builder.StoreSchema(Value);
    public static ConfigSimplex Deserialize(ref CellSlice slice) => new(ref slice);
}