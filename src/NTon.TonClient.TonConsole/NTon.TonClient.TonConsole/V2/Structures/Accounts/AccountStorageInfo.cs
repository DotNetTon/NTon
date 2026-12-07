using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Storage;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/AccountStorageInfo</remarks>
public readonly record struct AccountStorageInfo
{
    /// <inheritdoc cref="StorageInfo.DuePayment"/>
    [JsonPropertyName("due_payment")]
    public Grams DuePayment { get; init; }

    /// <inheritdoc cref="StorageInfo.LastPaid"/>
    [JsonPropertyName("last_paid")]
    public uint LastPaid { get; init; }

    /// <inheritdoc cref="StorageUsed.Bits"/>
    [JsonPropertyName("used_bits")]
    public ulong UsedBits { get; init; }

    /// <inheritdoc cref="StorageUsed.Cells"/>
    [JsonPropertyName("used_cells")]
    public ulong UsedCells { get; init; }

    /// <inheritdoc cref="StorageUsed.PublicCells"/>
    [JsonPropertyName("used_public_cells")]
    public ulong PublicUsedCells { get; init; }
}