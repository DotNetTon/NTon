using Moq;
using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Shard;
using NTon.Base.TLB.Stack;
using NTon.Wallets.Tests.Mocks;

namespace NTon.Wallets.Tests;

public class BasicWalletTest : BaseWalletTest
{
    private readonly BasicWalletMock _wallet;
    public BasicWalletTest()
    {
        Wallet = _wallet = new BasicWalletMock(Client.Object, KeyPair);
    }

    [Fact]
    public async Task SeqNo()
    {
        Assert.Equal(0U, _wallet.SeqNo);

        uint newValue = 10;
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreInteger(newValue);

        SetupRunSmcMethod(writer.EndStack());

        uint data = await _wallet.GetSeqNo(TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("seqno");
        Client.VerifyNoOtherCalls();

        Assert.Equal(newValue, data);
        Assert.Equal(_wallet.SeqNo, newValue);
    }

    [Fact]
    public virtual async Task GetPublicKey()
    {
        Hash result = Destination.Hash;
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreHash(result);

        SetupRunSmcMethod(writer.EndStack());

        Hash data = await _wallet.GetPublicKey(TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("get_public_key");
        Client.VerifyNoOtherCalls();

        Assert.Equal(result, data);
    }

    [Fact]
    public void ValidUntil()
    {
        Assert.NotEqual(TimeSpan.Zero, _wallet.ValidTimeout);
        Assert.Equal((uint)_wallet.ValidTimeout.TotalSeconds, _wallet.PublicValidTimeoutInSeconds);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => _wallet.ValidTimeout = TimeSpan.FromSeconds(-1)
        );
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _wallet.ValidTimeout = TimeSpan.Zero
        );
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _wallet.ValidTimeout = TimeSpan.FromSeconds((double)uint.MaxValue + 1)
        );
    }

    [Fact]
    public async Task StorageSeqNo()
    {
        Grams balance = Grams.FromCoins(10);
        uint seqNo = 20;

        Client
            .Setup(x => x.GetShardAccount(It.IsAny<IAddress>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ShardAccount
            {
                Account = new AccountExist
                {
                    Addr = null!,
                    StorageStat = null!,
                    Storage = new()
                    {
                        Balance = new CurrencyCollection { Grams = balance },
                        State = new AccountActive
                        {
                            StateInit = new()
                            {
                                Data = new WalletStorageMock { SeqNo = seqNo }.ToCell()
                            }
                        }
                    }
                }
            });

        await _wallet.SyncData(TestContext.Current.CancellationToken);

        Client.Verify(x => x.GetShardAccount(new Address(), It.IsAny<CancellationToken>()), Times.Once());
        Client.VerifyNoOtherCalls();

        Assert.Equal(AccountStatus.Active, _wallet.Status);
        Assert.Equal(balance, _wallet.Balance);
        Assert.Equal(seqNo, _wallet.SeqNo);
    }

    [Fact]
    public async Task IncrementSeqNo()
    {
        Assert.Equal(0U, _wallet.SeqNo);

        await _wallet.Transfer(
            new WalletTransfer(new Address(Hash.Zero)),
            TestContext.Current.CancellationToken
        );

        Assert.Equal(1U, _wallet.SeqNo);
        Client.Verify(x => x.SendMessage(It.IsAny<Message>(), It.IsAny<CancellationToken>()));
    }
}