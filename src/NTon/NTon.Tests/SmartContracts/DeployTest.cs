using Moq;
using NTon.Base.TLB;
using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Contracts;
using NTon.TLB;
using NTon.TonClient;

namespace NTon.Tests.SmartContracts;

public class DeployTest
{
    private static readonly Address Address = new(
        Hash.FromHex("5ACE54C0287DF0C5CC776ED8D3EA5CEF0ECF5BAF8D731BA78616C179393CEB4C"),
        Workchain.Masterchain
    );
    private readonly Mock<ITonClient> _clientMock = new();
    public DeployTest()
    {
        _clientMock
            .Setup(x => x.SendMessage(It.IsAny<Message>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync<Message, CancellationToken, ITonClient, Message>((x, _) => x);
    }

    [Fact]
    public void NeedToDeploy()
    {
        Contracts.SmartContract contract = new(_clientMock.Object, Address, AccountStatus.Active);
        Assert.False(contract.NeedToDeploy);

        contract = new(_clientMock.Object, Address, AccountStatus.Frozen);
        Assert.False(contract.NeedToDeploy);

        contract = new(_clientMock.Object, Address, AccountStatus.Uninit);
        Assert.True(contract.NeedToDeploy);

        contract = new(_clientMock.Object, Address);
        Assert.True(contract.NeedToDeploy);
    }

    [Fact]
    public async Task SuccessDeploy()
    {
        StateInit stateInit = new()
        {
            Code = Grams.FromCoins(50).ToCell(),
            Data = Grams.FromCoins(25).ToCell(),
        };
        SmartContract contract = new(_clientMock.Object, stateInit, Address.Workchain);

        Message message = await contract.Deploy(TestContext.Current.CancellationToken);

        _clientMock.Verify(x => x.SendMessage(message, It.IsAny<CancellationToken>()), Times.Once());

        Assert.IsType<ExtInMsgInfo>(message.Info);
        Assert.Equal(new ExtInMsgInfo
        {
            Source = MsgAddress.None,
            Destination = new MsgAddressStd(Address),
            ImportFee = Grams.Zero
        }, message.Info);
        Assert.Equal(stateInit, message.Init);
        Assert.Equal(Any.Empty, message.Body);
    }

    [Fact]
    public async Task SuccessDeployWithData()
    {
        StateInit stateInit = new()
        {
            Code = Grams.FromCoins(50).ToCell(),
            Data = Grams.FromCoins(25).ToCell(),
        };
        SmartContractMock contract = new(_clientMock.Object, stateInit, Address.Workchain);
        ITLBSchema body = contract.GetDeployBody();

        Message message1 = await contract.Deploy(TestContext.Current.CancellationToken);
        Message message2 = await contract.Deploy(body, TestContext.Current.CancellationToken);

        _clientMock.Verify(x => x.SendMessage(message1, It.IsAny<CancellationToken>()), Times.Exactly(2));

        Assert.IsType<ExtInMsgInfo>(message1.Info);
        Assert.Equal(new ExtInMsgInfo
        {
            Source = MsgAddress.None,
            Destination = new MsgAddressStd(Address),
            ImportFee = Grams.Zero
        }, message1.Info);
        Assert.Equal(stateInit, message1.Init);
        Assert.Equal(body, message1.Body);
        Assert.Equal(message1, message2);
    }

    [Fact]
    public async Task AlreadyDeploy()
    {
        SmartContract contract = new(_clientMock.Object, Address, AccountStatus.Active);

        InvalidOperationException ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => contract.Deploy(Any.Empty, TestContext.Current.CancellationToken)
        );
        Assert.Equal("Smart contract is already deployed.", ex.Message);
    }

    [Fact]
    public async Task MissingDeployStateInit()
    {
        SmartContract contract = new(_clientMock.Object, Address);

        InvalidOperationException ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => contract.Deploy(Any.Empty, TestContext.Current.CancellationToken)
        );
        Assert.Equal($"For deploying smart contract parameter {nameof(SmartContract.DeployStateInit)} should be specified.", ex.Message);
    }
    private class SmartContractMock(ITonClient client, StateInit deployStateInit, Workchain workchain = Workchain.Basechain)
        : SmartContract(client, deployStateInit, workchain)
    {
        public override ITLBSchema GetDeployBody() => Grams.FromCoins(100);
    }
}