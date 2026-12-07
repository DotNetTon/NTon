using System.Text.Json.Serialization;
using NTon.Base.TLB.VarInteger;
using NTon.TLB;

namespace NTon.Base.TLB.Storage;

[TLBSchema("storage_used$_ " +
    "cells:(VarUInteger 7) " +
    "bits:(VarUInteger 7) " +
    "= StorageUsed"
)]
public record StorageUsed : TLBSchema, IDeserializableTLBSchema<StorageUsed>
{
    [JsonPropertyName("cells")]
    public VarUInt7 Cells { get; init; } = VarUInt7.Zero;

    [JsonPropertyName("bits")]
    public VarUInt7 Bits { get; init; } = VarUInt7.Zero;

    /// <inheritdoc/>
    public StorageUsed() { }

    /// <inheritdoc/>
    public StorageUsed(ref CellSlice slice) : base(ref slice)
    {
        Cells = new(ref slice);
        Bits = new(ref slice);
    }
    public override int GetPayloadSize() => Cells.GetPayloadSize() + Bits.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(Cells);
        builder.StoreSchema(Bits);
    }
    public static StorageUsed Deserialize(ref CellSlice slice) => new(ref slice);
}