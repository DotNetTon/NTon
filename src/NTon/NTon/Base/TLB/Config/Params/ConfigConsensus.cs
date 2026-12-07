using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter provides the configuration for the consensus protocol above catchain (Param 28) in the TON Blockchain.
/// The consensus protocol is a crucial component of a blockchain network, and it ensures that all nodes agree on the state of the distributed ledger.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-29-consensus-config"/>
[TLBSchema("_ ConsensusConfig = ConfigParam 29")]
public record ConfigConsensus : TLBSchema, IConfigParam, IDeserializableTLBSchema<ConfigConsensus>
{
    public static int Key => 29;
    public required ConsensusConfig Value { get; init; }

    /// <inheritdoc/>
    public ConfigConsensus() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ConfigConsensus(ref CellSlice slice) : base(ref slice) => Value = slice.Load<ConsensusConfig>();
    public override int GetPayloadSize() => Value.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder) => builder.StoreSchema(Value);
    public static ConfigConsensus Deserialize(ref CellSlice slice) => new(ref slice);
}