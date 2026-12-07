using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Transactions;
using NTon.Dex.StonFi.TLB;
using NTon.Jetton.Dex;
using NTon.TonClient;
using NTon.TonClient.DataStreams;

namespace NTon.Dex.StonFi.Utils;

public class TradesPoolStream : ITradesStream
{
    public ITonClient Client => _poolStream.Client;
    public bool Started => _poolStream.Started;

    public event ITradesStream.TradeEvent OnTrade = delegate { };
    public event IDataStream.ErrorEvent OnError = delegate { };

    private readonly IAddress _token0Address;
    private readonly IAddress _token1Address;
    private readonly IAccountStream _poolStream;
    private bool _isDisposed;
    public TradesPoolStream(IAccountStream poolStream, IAddress token0Address, IAddress token1Address)
    {
        _token0Address = token0Address;
        _token1Address = token1Address;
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
            Any inBody = (Any)transaction.InMessage.Body;
            PayToV2? payTo = null;

            foreach (Ref<Message> outMessage in transaction.OutMessages.Values)
            {
                Any outBody = (Any)outMessage.Value.Body;

                if (outBody.TryCastTo(out payTo))
                    break;
            }

            if (
                payTo is { Token0Address: MsgAddressStd token0Address, Token1Address: MsgAddressStd token1Address } &&
                token0Address.AddressEquals(_token0Address) &&
                token1Address.AddressEquals(_token1Address) &&
                inBody.TryCastTo(out PoolV2Swap? poolSwap)
            )
            {
                PostTrade(payTo, poolSwap, intMsgInfo);
            }
        }
    }
    protected virtual void PostTrade(PayToV2 payTo, PoolV2Swap poolSwap, IntMsgInfo intMsgInfo)
    {
        if (poolSwap.RightAmount > Coins.Zero && payTo.Amount0Out > Coins.Zero)
        {
            OnTrade(
                poolSwap.RightAmount.ToCoins() / payTo.Amount0Out.ToCoins(),
                poolSwap.RightAmount,
                true,
                intMsgInfo.CreatedAt
            );
        }
        else if (poolSwap.LeftAmount > Coins.Zero && payTo.Amount1Out > Coins.Zero)
        {
            OnTrade(
                payTo.Amount1Out.ToCoins() / poolSwap.LeftAmount.ToCoins(),
                payTo.Amount1Out,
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