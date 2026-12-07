using Moq;
using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.Crypto.Ed25519;
using NTon.TLB;
using NTon.TLB.Cells;
using NTon.TonClient;

namespace NTon.Wallets.Tests.Mocks;

public abstract class WalletTransferAssert
{
    protected Mock<ITonClient> Client { get; } = new();
    protected Mock<IWallet> Wallet { get; } = new();
    protected IWalletManagedSmartContract SourceContract
    {
        get => field ?? throw new Exception($"Need to specify property {nameof(WalletTransferAssert)}.{SourceContract}.");
        set;
    }

    public Address WalletAddress { get; set; } = Address.CreateRandom();
    public Ed25519KeyPair WalletKeyPair { get; set; } = new();
    public WalletTransferAssert()
    {
        Wallet.SetupGet(x => x.Address).Returns(() => WalletAddress);
        Wallet.SetupGet(x => x.TonClient).Returns(Client.Object);
        Wallet.SetupGet(x => x.Keys).Returns(() => WalletKeyPair);
        Wallet
            .Setup(x => x.Transfer(It.IsAny<WalletTransfer>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync<WalletTransfer, CancellationToken, IWallet, Message>(
                (x, _) => new Message
                {
                    Info = new ExtInMsgInfo
                    {
                        Source = MsgAddress.None,
                        Destination = new MsgAddressStd(SourceContract.Address)
                    },
                    Body = x.CreateMessage()
                }
            );
        Wallet
            .Setup(x => x.Transfer(It.IsAny<IReadOnlyList<IWalletTransfer>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync<IReadOnlyList<IWalletTransfer>, CancellationToken, IWallet, Message>(
                (x, _) =>
                {
                    CellBuilder builder = Cell.BeginCell();

                    foreach (IWalletTransfer transfer in x)
                        builder.StoreRefSchema(transfer.CreateMessage());

                    return new Message
                    {
                        Info = new ExtInMsgInfo
                        {
                            Source = MsgAddress.None,
                            Destination = new MsgAddressStd(SourceContract.Address)
                        },
                        Body = new Any(builder.EndCell()),
                    };
                }
            );
    }
    protected Body AssertMessage<Body>(
        Message message,
        Grams? value = null,
        StateInit? stateInit = null,
        IAddress? destinationAddress = null
    )
        where Body : ITLBSchema
    {
        MessageRelaxed messageRelaxed = Assert.IsType<MessageRelaxed>(message.Body, exactMatch: false);
        IntMsgInfoRelaxed msgInfo = Assert.IsType<IntMsgInfoRelaxed>(messageRelaxed.Info, exactMatch: false);
        Body body = Assert.IsType<Body>(messageRelaxed.Body, exactMatch: false);

        Wallet.Verify(x => x.Transfer(It.IsAny<WalletTransfer>(), It.IsAny<CancellationToken>()));

        Assert.Equal(MsgAddress.None, msgInfo.Source);
        Assert.Equal(new MsgAddressStd(destinationAddress ?? SourceContract.Address), msgInfo.Destination);
        Assert.Equal(value ?? SourceContract.DefaultGas, msgInfo.Value.Grams);
        Assert.Equal(stateInit, messageRelaxed.Init);

        return body;
    }
    protected void SetupRunSmcMethod(VmStack resultStack)
    {
        Client
            .Setup(x => x.RunSmcMethod(It.IsAny<IAddress>(), It.IsAny<string>(), It.IsAny<VmStack>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(resultStack);
    }
    protected void SetupRunSmcMethod(IVmStackSchema schema)
        => SetupRunSmcMethod(schema.ToVmStack().CloneReverse());
    protected void VerifyRunSmcMethod(string method, VmStack? @params = null)
    {
        Client.Verify(x => x.RunSmcMethod(
            SourceContract.Address,
            method,
            @params,
            It.IsAny<CancellationToken>()
        ));
    }
    protected void VerifyRunSmcMethod(string method) => VerifyRunSmcMethod(method, @params: null!);
    protected void VerifyRunSmcMethod(string method, IVmStackSchema? schema = null)
        => VerifyRunSmcMethod(method, schema?.ToVmStack());
}