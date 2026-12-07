using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Storage;
using NTon.TLB;

namespace NTon.Base.TLB.AccountInfo;

/// <summary>
/// The state of an existent smart contract.
/// </summary>
/// <seealso href="https://docs.ton.org/learn/overviews/addresses#addresses-state"/>
[TLBSchema("account$1 " +
    "addr:MsgAddressInt " +
    "storage_stat:StorageInfo " +
    "storage:AccountStorage " +
    "= Account"
)]
public record AccountExist : Account
{
    /// <summary>
    /// The smart contract address.
    /// </summary>
    [JsonPropertyName("addr")]
    public required MsgAddressInt Addr { get; init; }

    [JsonPropertyName("storage_stat")]
    public required StorageInfo StorageStat { get; init; }

    [JsonPropertyName("storage")]
    public required AccountStorage Storage { get; init; }

    /// <inheritdoc/>
    public AccountExist() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal AccountExist(ref CellSlice slice) : base(ref slice)
    {
        Addr = slice.Load<MsgAddressInt>();
        StorageStat = new(ref slice);
        Storage = new(ref slice);
    }
    public override int GetPayloadSize()
        => 1 + Addr.GetPayloadSize() + StorageStat.GetPayloadSize() + Storage.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreBit(true); // account$1
        builder.StoreSchema(Addr);
        builder.StoreSchema(StorageStat);
        builder.StoreSchema(Storage);
    }
}