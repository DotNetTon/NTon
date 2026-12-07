using System.Text.Json.Serialization;
using NTon.Base.TLB.Transactions;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/TransactionType</remarks>
[JsonConverter(typeof(JsonStringEnumConverter<TonApiTransactionType>))]
public enum TonApiTransactionType
{
    /// <inheritdoc cref="OrdinaryTransaction"/>
    TransOrd,

    /// <inheritdoc cref="TickTockTransaction"/>
    TransTickTock,

    /// <inheritdoc cref="SplitPrepareTransaction"/>
    TransSplitPrepare,

    /// <inheritdoc cref="SplitInstallTransaction"/>
    TransSplitInstall,

    /// <inheritdoc cref="MergePrepareTransaction"/>
    TransMergePrepare,

    /// <inheritdoc cref="MergeInstallTransaction"/>
    TransMergeInstall,

    /// <inheritdoc cref="StorageTransaction"/>
    TransStorage
}