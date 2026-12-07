using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter represents the reward for block creation in the TON Blockchain.
/// Nanograms are nanoTON, thus, the reward for block creation in the masterchain equals 1.7 TON,
/// and in the basic workchain - 1.0 TON (meanwhile, in the event of a workchain split,
/// the block reward also splits: if there are two shardchains in the workchain,
/// then the shard block reward will be 0.5 TON).
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-14-block-reward"/>
[TLBSchema("_ BlockCreateFees = ConfigParam 14")]
[TLBSchema("block_grams_created#6b masterchain_block_fee:Grams basechain_block_fee:Grams = BlockCreateFees")]
public record BlockCreateFees : TLBSchema, IConfigParam, IDeserializableTLBSchema<BlockCreateFees>
{
    internal const byte OpCode = 0x6B;
    public static int Key => 14;

    [JsonPropertyName("masterchain_block_fee")]
    public Grams MasterchainBlockFee { get; init; } = Grams.Zero;

    [JsonPropertyName("basechain_block_fee")]
    public Grams BasechainBlockFee { get; init; } = Grams.Zero;

    /// <inheritdoc/>
    public BlockCreateFees() { }

    /// <inheritdoc/>
    public BlockCreateFees(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(), ref slice);

        MasterchainBlockFee = new(ref slice);
        BasechainBlockFee = new(ref slice);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreSchema(MasterchainBlockFee);
        builder.StoreSchema(BasechainBlockFee);
    }
    public static BlockCreateFees Deserialize(ref CellSlice slice) => new(ref slice);
}