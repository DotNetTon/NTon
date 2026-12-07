using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Cells;
using NTon.TLB.Cells.Exotic;

namespace NTon.Base.TLB.Blocks;

/// <summary>
/// The structure that represents the update of the specified data.
/// </summary>
/// <typeparam name="T">The type of data.</typeparam>
[TLBSchema("!merkle_update#04 {X:Type} " +
    "old_hash:bits256 " +
    "new_hash:bits256 " +
    "old_depth:uint16 " +
    "new_depth:uint16 " +
    "old:^X " +
    "new:^X " +
    "= MERKLE_UPDATE X"
)]
public record MerkleUpdate<T> : TLBSchema, IDeserializableTLBSchema<MerkleUpdate<T>>
    where T : IDeserializableTLBSchema<T>
{
    /// <summary>
    /// The old hash of a cell.
    /// </summary>
    [JsonPropertyName("old_hash")]
    public Hash OldHash { get; init; } = Hash.Zero;

    /// <summary>
    /// The new hash of a cell.
    /// </summary>
    [JsonPropertyName("new_hash")]
    public Hash NewHash { get; init; } = Hash.Zero;

    /// <summary>
    /// The old depth of a cell.
    /// </summary>
    [JsonPropertyName("old_depth")]
    public short OldDepth { get; init; }

    /// <summary>
    /// The new depth of a cell.
    /// </summary>
    [JsonPropertyName("new_depth")]
    public short NewDepth { get; init; }

    /// <summary>
    /// The old data.
    /// </summary>
    [JsonPropertyName("old")]
    public required T Old { get; init; }

    /// <summary>
    /// The new data.
    /// </summary>
    [JsonPropertyName("new")]
    public required T New { get; init; }

    /// <inheritdoc/>
    public MerkleUpdate() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public MerkleUpdate(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode((byte)CellType.MerkleUpdate, slice.LoadUInt8(), ref slice);

        OldHash = new(ref slice);
        NewHash = new(ref slice);
        OldDepth = slice.LoadInt16();
        NewDepth = slice.LoadInt16();
        Old = slice.LoadRef<T>();
        New = slice.LoadRef<T>();
    }
    public override int GetPayloadSize() => 552;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8((byte)CellType.MerkleUpdate);
        builder.StoreSchema(OldHash);
        builder.StoreSchema(NewHash);
        builder.StoreInt16(OldDepth);
        builder.StoreInt16(NewDepth);
        builder.StoreRef(Old is null ? PrunedCell.FromHash(OldHash, 0) : Old.ToCell());
        builder.StoreRef(New is null ? PrunedCell.FromHash(NewHash, 0) : New.ToCell());
    }
    public static MerkleUpdate<T> Deserialize(ref CellSlice slice) => new(ref slice);
}