using Moq;
using NTon.Base.TLB;
using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Shard;
using NTon.Base.TLB.Stack;
using NTon.Crypto.Ed25519;
using NTon.TLB;
using NTon.TLB.Cells;
using NTon.TonClient;

namespace NTon.Wallets.Tests;

public abstract class BaseWalletTest
{
    protected Mock<ITonClient> Client { get; } = new();
    protected IWallet Wallet { get; set; } = null!;
    protected Ed25519KeyPair KeyPair { get; } = new(
        Convert.FromBase64String("Nc+NAHuP34ff6J4s58TxB+GC3Y1x9qb8a/D2gS9kiao=")
    );
    protected Address Destination { get; } = new(Hash.FromBase64("sMPhyKwl3yxjuL33gX5vQitQ/UZOTosqDVciPhGizxQ="));
    public BaseWalletTest()
    {
        Client
            .Setup(x => x.GetShardAccount(It.IsAny<IAddress>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ShardAccount { Account = Account.None });
        Client
            .Setup(x => x.SendMessage(It.IsAny<Message>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync<Message, CancellationToken, ITonClient, Message>((x, _) => x);
    }
    protected Body AssertMessage<Body>(
        Message message,
        Grams? importFee = null,
        StateInit? stateInit = null
    )
        where Body : ITLBSchema
    {
        ExtInMsgInfo msgInfo = Assert.IsType<ExtInMsgInfo>(message.Info, exactMatch: false);
        Body body = Assert.IsType<Body>(message.Body, exactMatch: false);

        Client.Verify(x => x.SendMessage(message, It.IsAny<CancellationToken>()));

        Assert.Equal(MsgAddress.None, msgInfo.Source);
        Assert.Equal(new MsgAddressStd(Wallet.Address), msgInfo.Destination);
        Assert.Equal(importFee ?? Grams.Zero, msgInfo.ImportFee);
        Assert.Equal(stateInit, message.Init);

        return body;
    }
    protected void SetupRunSmcMethod(VmStack resultStack)
    {
        Client
            .Setup(x => x.RunSmcMethod(
                It.IsAny<IAddress>(),
                It.IsAny<string>(),
                It.IsAny<VmStack>(),
                It.IsAny<CancellationToken>()
            ))
            .ReturnsAsync(resultStack);
    }
    protected void VerifyRunSmcMethod(string method, VmStack? @params = null)
    {
        Client.Verify(x => x.RunSmcMethod(
            Wallet.Address,
            method,
            @params,
            It.IsAny<CancellationToken>()
        ));
    }
    protected void VerifyRunSmcMethod(string method) => VerifyRunSmcMethod(method, @params: null!);
    protected void AssertResolving<T>(Cell cell)
    {
        Message message = new()
        {
            Info = new ExtInMsgInfo { Destination = new MsgAddressStd(Destination) },
            Body = new Any(cell)
        };

        Assert.True(WalletSchemaResolver.TryResolve(message, out ITLBSchema? schema));
        Assert.NotNull(schema);
        Assert.IsType<T>(schema);
    }
}