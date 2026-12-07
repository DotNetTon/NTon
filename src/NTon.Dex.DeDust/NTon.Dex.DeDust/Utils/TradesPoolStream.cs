using NTon.Base.TLB;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Transactions;
using NTon.Dex.DeDust.TLB;
using NTon.Jetton.Dex;
using NTon.TonClient;
using NTon.TonClient.DataStreams;

namespace NTon.Dex.DeDust.Utils;

public class TradesPoolStream : ITradesStream
{
    public ITonClient Client => _poolStream.Client;
    public bool Started => _poolStream.Started;

    public event ITradesStream.TradeEvent OnTrade = delegate { };
    public event IDataStream.ErrorEvent OnError = delegate { };

    private readonly Asset _asset0;
    private readonly Asset _asset1;
    private readonly IAccountStream _poolStream;
    private bool _isDisposed = false;
    public TradesPoolStream(IAccountStream poolStream, Asset asset0, Asset asset1)
    {
        _asset0 = asset0;
        _asset1 = asset1;
        _poolStream = poolStream;
        _poolStream.AccountTransactionsEnabled = true;
        _poolStream.OnAccountTransaction += OnPoolTransaction;
        _poolStream.OnError += OnError;
    }
    public Task StartAsync(CancellationToken cancellationToken = default)
        => _poolStream.StartAsync(cancellationToken);
    public Task StopAsync(CancellationToken cancellationToken = default)
        => _poolStream.StopAsync(cancellationToken);
    protected virtual void OnPoolTransaction(Transaction transaction)
    {
        if (
            transaction.InMessage is not null &&
            transaction.InMessage.Info is IntMsgInfo intMsgInfo &&
            transaction.OutMessagesCount > 0
        )
        {
            SwapEvent? swapEvent = null;

            foreach (Ref<Message> outMessage in transaction.OutMessages.Values)
            {
                Any outBody = (Any)outMessage.Value.Body;

                if (outBody.TryCastTo(out swapEvent))
                    break;
            }

            if (swapEvent is not null)
                PostTrade(swapEvent, intMsgInfo);
        }
    }
    protected virtual void PostTrade(SwapEvent swapEvent, IntMsgInfo intMsgInfo)
    {
        if (_asset0.AddressEquals(swapEvent.AssetIn) && _asset1.AddressEquals(swapEvent.AssetOut))
        {
            OnTrade(
                swapEvent.AmountIn.ToCoins() / swapEvent.AmountOut.ToCoins(),
                swapEvent.AmountIn,
                true,
                intMsgInfo.CreatedAt
            );
        }
        else if (_asset1.AddressEquals(swapEvent.AssetIn) && _asset0.AddressEquals(swapEvent.AssetOut))
        {
            OnTrade(
                swapEvent.AmountOut.ToCoins() / swapEvent.AmountIn.ToCoins(),
                swapEvent.AmountOut,
                false,
                intMsgInfo.CreatedAt
            );
        }
    }
    public async ValueTask DisposeAsync()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;
            await _poolStream.DisposeAsync().ConfigureAwait(false);
        }

        GC.SuppressFinalize(this);
    }
}