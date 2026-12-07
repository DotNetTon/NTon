using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Storage;

[TLBSchema("storage_extra_info$001 dict_hash:uint256 = StorageExtraInfo")]
public record StorageExtraInfo : StorageExtra
{
    [JsonPropertyName("dict_hash")]
    public Hash DictionaryHash { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public StorageExtraInfo() { }

    /// <inheritdoc/>
    internal StorageExtraInfo(ref CellSlice slice) : base(ref slice) => DictionaryHash = new(ref slice);
    public override int GetPayloadSize() => 259;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreBits(false, 2);
        builder.StoreBit(true); // storage_extra_info$001
        builder.StoreSchema(DictionaryHash);
    }
}