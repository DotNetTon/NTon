using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Transactions;

/// <seealso href="https://docs.ton.org/develop/data-formats/transaction-layout#hash_update"/>
[TLBSchema("update_hashes#72 {X:Type} old_hash:bits256 new_hash:bits256 = HASH_UPDATE X")]
public record HashUpdate : TLBSchema, IDeserializableTLBSchema<HashUpdate>
{
    internal const byte OpCode = 0x72;

    /// <summary>
    /// The hash of the account state before executing the transaction.
    /// </summary>
    [JsonPropertyName("old_hash")]
    public Hash OldHash { get; init; } = Hash.Zero;

    /// <summary>
    /// The hash of the account state after executing the transaction.
    /// </summary>
    [JsonPropertyName("new_hash")]
    public Hash NewHash { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public HashUpdate() { }

    /// <inheritdoc/>
    public HashUpdate(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(), ref slice);

        OldHash = new(ref slice);
        NewHash = new(ref slice);
    }
    public override int GetPayloadSize() => 520;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreSchema(OldHash);
        builder.StoreSchema(NewHash);
    }
    public static HashUpdate Deserialize(ref CellSlice slice) => new(ref slice);
}