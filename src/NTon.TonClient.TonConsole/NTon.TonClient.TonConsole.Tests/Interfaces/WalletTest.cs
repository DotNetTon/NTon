using NTon.Base.TLB.Currency;
using NTon.TLB.Cells;
using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests.Interfaces;

public class WalletTest : BaseTonApiClientTest
{
    protected WalletApiInterface ApiInterface { get; }
    public WalletTest() => ApiInterface = Api.Wallet;

    [Fact]
    public async Task TonConnectProof()
    {
        ByteArray bytes = new(AssertSchema.EventId.AsSpan().ToArray());
        HttpHandler.SetupResponse("AuthToken");
        ReadOnlyMemory<byte> token = await ApiInterface.TonConnectProof(new()
        {
            Address = AssertSchema.Address,
            Proof = new()
            {
                Payload = bytes,
                Signature = AssertSchema.Signature,
                StateInit = bytes,
                Timestamp = 1678275313,
                Domain = new()
                {
                    LengthBytes = 1073741824,
                    Value = "string"
                }
            }
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Post, "/v2/wallet/auth/proof", "TonConnectProof");
        Assert.True(bytes.Span.SequenceEqual(token.Span));
    }

    [Fact]
    public async Task AccountSeqno()
    {
        HttpHandler.SetupResponse("Seqno");
        uint seqNo = await ApiInterface.AccountSeqno(AssertSchema.Address, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/wallet/{AssertSchema.Address.ToFriendlyString()}/seqno");
        Assert.Equal(1073741824U, seqNo);
    }

    [Fact]
    public async Task WalletsByPublicKey()
    {
        HttpHandler.SetupResponse("Accounts");
        IReadOnlyList<TonApiAccount> accounts = await ApiInterface.WalletsByPublicKey(
            AssertSchema.Address.Hash.Bytes,
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, $"/v2/pubkeys/{Convert.ToHexString(AssertSchema.Address.Hash.AsSpan())}/wallets");
        Assert.Single(accounts);
        AssertSchema.Account(accounts[0]);
    }

    [Fact]
    public async Task EmulateMessageToWallet()
    {
        EmulateMessageToWalletRequest request = new()
        {
            Data = new()
            {
                BoC = Cell.Empty.ToBoC(),
                Params = [
                    new()
                    {
                        Address = AssertSchema.Address,
                        Balance = new Grams(10000000000)
                    }
                ]
            }
        };
        HttpHandler.SetupResponse("MessageConsequences");
        MessageConsequences messageConsequences = await ApiInterface.EmulateMessageToWallet(
            request,
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Post, "/v2/wallet/emulate", "EmulationBoc");
        AssertSchema.MessageConsequences(messageConsequences);

        await ApiInterface.EmulateMessageToWallet(request with
        {
            AcceptLanguage = "ru-RU; q=0.5"
        }, TestContext.Current.CancellationToken);
        AssertRequest(
            HttpMethod.Post,
            "/v2/wallet/emulate",
            "EmulationBoc",
            new()
            {
                { HttpExtensions.HeaderAcceptLanguage, "ru-RU; q=0.5" }
            }
        );
    }
}