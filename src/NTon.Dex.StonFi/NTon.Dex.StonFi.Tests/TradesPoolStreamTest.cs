using Moq;
using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Transactions;
using NTon.Dex.StonFi.TLB;
using NTon.Dex.StonFi.Utils;
using NTon.TonClient.DataStreams;

namespace NTon.Dex.StonFi.Tests;

public class TradesPoolStreamTest
{
    private readonly TradesPoolStream _tradesStream;
    private readonly Mock<IAccountStream> _poolStream = new();
    public TradesPoolStreamTest()
    {
        _tradesStream = new(_poolStream.Object, Address.Zero, Address.Zero);
    }

    [Theory]
    [InlineData(0, 16301189000, 8510945041038, 0, 0.00191532067489557, 16301189000, true)]
    [InlineData(72063898883611, 0, 0, 135941495409, 0.00188640217244638, 135941495409, false)]
    public void SingleMessage(
        ulong leftAmount,
        ulong rightAmount,
        ulong amount0Out,
        ulong amount1Out,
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

            Assert.Equal(comparePrice, decimal.Round(price, 17));
            Assert.Equal(compareAmount, amount);
            Assert.Equal(compareIsBuy, isBuy);
            Assert.Equal(createdAt, timestamp);
        };
        _poolStream.Raise(x => x.OnAccountTransaction += null, GetTransaction(
            createdAt,
            leftAmount,
            rightAmount,
            amount0Out,
            amount1Out
        ));

        Assert.Equal(1, countEvents);
    }
    private static Transaction GetTransaction(
        uint createdAt,
        ulong leftAmount,
        ulong rightAmount,
        ulong amount0Out,
        ulong amount1Out
    )
    {
        Message inMessage = new()
        {
            Info = new IntMsgInfo
            {
                Source = new MsgAddressStd(),
                Destination = new MsgAddressStd(),
                CreatedAt = createdAt
            },
            Body = new Any(new PoolV2Swap
            {
                LeftAmount = new Coins(leftAmount),
                RightAmount = new Coins(rightAmount),
                Payload = new RouterV2Swap { Body = new() }
            })
        };
        Message outMessage = new()
        {
            Info = null!,
            Body = new Any(new PayToV2
            {
                Token0Address = new MsgAddressStd(Address.Zero),
                Token1Address = new MsgAddressStd(Address.Zero),
                Amount0Out = new(amount0Out),
                Amount1Out = new(amount1Out)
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