using NTon.Base.TLB.Currency;
using NTon.TLB;

namespace NTon.Dex.DeDust.TLB;

/// <summary>
/// Parameters for making a deposit of liquidity.
/// </summary>
public readonly struct DepositLiquidityParams
{
    /// <inheritdoc cref="NTon.Base.TLB.Query.IQuerySchema.QueryId"/>
    public ulong? QueryId { get; init; }
    public required PoolParams PoolParams { get; init; }
    public required Coins MinLpAmount { get; init; }
    public required Coins Asset0TargetBalance { get; init; }
    public required Coins Asset1TargetBalance { get; init; }
    public ITLBSchema? FulfillPayload { get; init; }
    public ITLBSchema? RejectPayload { get; init; }
}