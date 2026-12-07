using NTon.Base.TLB.Currency;
using NTon.Utils;

namespace NTon.Jetton.Dex;

public class DexSwapParams
{
    public required Coins Amount { get; init; }
    public TimeSpan TxTimeout { get; init; } = TimeSpan.FromSeconds(30);
    public ulong QueryId { get; init; } = QueryIdGenerator.GetUInt64();
    public Coins MinimumOut { get; init; } = Coins.OneNano;
    public uint GetTxDeadline()
    {
        return (uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds() + (uint)TxTimeout.TotalSeconds;
    }
}