using System.Text.Json.Serialization;
using NTon.TL;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon;

/// <summary>
/// Represents a transaction identifier.
/// </summary>
[TLSchema("TransactionIdent hash:int256 lt:ulong")] // not real schema
public record TransactionIdent :
    TLSchema<TransactionIdent>,
    IDeserializableTLBSchema<TransactionIdent>,
    IDeserializableTLSchema
{
    /// <summary>
    /// The hash of the transaction.
    /// </summary>
    [JsonPropertyName("hash")]
    public Hash Hash { get; init; } = Hash.Zero;

    /// <summary>
    /// The lt of the transaction.
    /// </summary>
    [JsonPropertyName("lt")]
    public ulong Lt { get; init; }

    /// <inheritdoc/>
    public TransactionIdent() { }

    /// <inheritdoc cref="TLBSchema(ref CellSlice)"/>
    public TransactionIdent(ref CellSlice slice)
    {
        Hash = new(ref slice);
        Lt = slice.LoadUInt64();
    }

    /// <inheritdoc/>
    public TransactionIdent(ref TLReader reader)
    {
        Hash = new(ref reader);
        Lt = reader.ReadUInt64();
    }
    public int GetPayloadSize() => 320;
    public void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(Hash);
        builder.StoreUInt64(Lt);
    }
    public Cell ToCell(bool useSourceCell = true) => Cell.FromSchema(this);
    public Hash GetHash(bool useSourceCell = true) => ToCell(useSourceCell).GetHash();
    public override int GetPayloadSize(bool withOpCode) => Hash.GetPayloadSize(false) + 8;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        writer.WriteSchema(Hash, false);
        writer.Write(Lt);
    }
    public static TransactionIdent Deserialize(ref CellSlice slice) => new(ref slice);
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new TransactionIdent(ref reader);
}