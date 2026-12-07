using NTon.Base.TLB.Currency;
using NTon.TonClient.DataStreams;

namespace NTon.Jetton.Dex;

public interface ITradesStream : IDataStream
{
    delegate void TradeEvent(decimal price, Coins amount, bool isBuy, uint timestamp);
    event TradeEvent OnTrade;
}