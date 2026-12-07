using Moq;
using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Transactions;
using NTon.Dex.DeDust.TLB;
using NTon.Dex.DeDust.Utils;
using NTon.TonClient.DataStreams;

namespace NTon.Dex.DeDust.Tests;

public class TradesPoolStreamTest
{
    private readonly TradesPoolStream _tradesStream;
    private readonly Mock<IAccountStream> _poolStream = new();
    private readonly NativeAsset _asset0 = NativeAsset.Instance;
    private readonly JettonAsset _asset1 = new(Address.CreateRandom());
    public TradesPoolStreamTest()
    {
        _tradesStream = new(_poolStream.Object, _asset0, _asset1);
    }

    [Theory]
    [InlineData(1500000000, 2766914133, true, 0.542120184399665, 1500000000, true)]
    [InlineData(885010580, 477342460, false, 0.539363563314689, 477342460, false)]
    [InlineData(13002742569, 7006929882, false, 0.538880920299484, 7006929882, false)]
    public void SingleMessage(
        ulong amountIn,
        ulong amountOut,
        bool isAsset0InAsset,
        decimal comparePrice,
        ulong compareAmount,
        bool compareIsBuy
    )
    {
        uint createdAt = (uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        int countEvents = 0;

        _tradesStream.OnTrade += (price, amount, isBuy, timestamp) =>
        {
            countEvents++;

            Assert.Equal(comparePrice, decimal.Round(price, 15));
            Assert.Equal(compareAmount, amount);
            Assert.Equal(compareIsBuy, isBuy);
            Assert.Equal(createdAt, timestamp);
        };
        _poolStream.Raise(x => x.OnAccountTransaction += null, GetTransaction(
            createdAt,
            amountIn,
            amountOut,
            isAsset0InAsset ? _asset0 : _asset1,
            isAsset0InAsset ? _asset1 : _asset0
        ));

        Assert.Equal(1, countEvents);
    }
    private static Transaction GetTransaction(
        uint createdAt,
        ulong amountIn,
        ulong amountOut,
        Asset assetIn,
        Asset assetOut
    )
    {
        MsgAddressStd senderAddress = new(Address.CreateRandom());
        Message inMessage = new()
        {
            Info = new IntMsgInfo
            {
                Source = new MsgAddressStd(),
                Destination = new MsgAddressStd(),
                CreatedAt = createdAt
            },
            Body = new Any(new SwapExternal
            {
                Amount = new Coins(amountIn),
                SenderAddress = senderAddress,
                Current = new(),
                Params = new()
            })
        };
        Message outMessage = new()
        {
            Info = null!,
            Body = new Any(new SwapEvent
            {
                AssetIn = assetIn,
                AssetOut = assetOut,
                AmountIn = new(amountIn),
                AmountOut = new(amountOut),
                SenderAddress = senderAddress
            })
        };
        Transaction transaction = new()
        {
            InMessage = inMessage,
            OutMessagesCount = 1,
            OutMessages = new() { { 0, outMessage } },
            StateUpdate = new(),
            Description = null!
        };

        return transaction;
    }
}