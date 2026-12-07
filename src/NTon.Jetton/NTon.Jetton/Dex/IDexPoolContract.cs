using NTon.Base.TLB.Currency;
using NTon.Contracts;

namespace NTon.Jetton.Dex;

/// <summary>
/// The liquidity pool of a trading pair.
/// </summary>
public interface IDexPoolContract : ISmartContract
{
    ITradesStream GetTradesStream();
    Task<(Coins, Coins)> GetReserves(CancellationToken cancellationToken = default); 
}