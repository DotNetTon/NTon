using Moq;
using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Contracts;
using NTon.TLB;
using NTon.TonClient;

namespace NTon.Tests.SmartContracts;

public class SendMessageTest
{
    private static readonly Address Address = new(
        Hash.FromHex("5ACE54C0287DF0C5CC776ED8D3EA5CEF0ECF5BAF8D731BA78616C179393CEB4C"),
        Workchain.Masterchain
    );
    private readonly Mock<ITonClient> _clientMock = new();
    public SendMessageTest()
    {
        _clientMock
            .Setup(x => x.SendMessage(It.IsAny<Message>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync<Message, CancellationToken, ITonClient, Message>((x, _) => x);
    }

    [Fact]
    public async Task SendWithoutDeploy()
    {
        ITLBSchema body = Grams.FromCoins(1);
        SmartContract contract = new(_clientMock.Object, Address, AccountStatus.Active);

        Assert.False(contract.NeedToDeploy);

        Message message = await contract.SendMessage(body, TestContext.Current.CancellationToken);

        _clientMock.Verify(x => x.SendMessage(message, It.IsAny<CancellationToken>()), Times.Once());

        Assert.IsType<ExtInMsgInfo>(message.Info);
        Assert.Equal(new ExtInMsgInfo
        {
            Source = MsgAddress.None,
            Destination = new MsgAddressStd(Address),
            ImportFee = Grams.Zero
        }, message.Info);
        Assert.Null(message.Init);
        Assert.Equal(body, message.Body);
    }

    [Fact]
    public async Task SendWithDeploy()
    {
        ITLBSchema body = Grams.FromCoins(100);
        StateInit stateInit = new()
        {
            Code = Grams.FromCoins(50).ToCell(),
            Data = Grams.FromCoins(25).ToCell(),
        };
        SmartContract contract = new(_clientMock.Object, stateInit, Address.Workchain);

        Assert.True(contract.NeedToDeploy);

        Message message = await contract.SendMessage(body, TestContext.Current.CancellationToken);

        _clientMock.Verify(x => x.SendMessage(message, It.IsAny<CancellationToken>()), Times.Once());

        Assert.IsType<ExtInMsgInfo>(message.Info);
        Assert.Equal(new ExtInMsgInfo
        {
            Source = MsgAddress.None,
            Destination = new MsgAddressStd(Address),
            ImportFee = Grams.Zero
        }, message.Info);
        Assert.Equal(stateInit, message.Init);
        Assert.Equal(body, message.Body);
    }
}