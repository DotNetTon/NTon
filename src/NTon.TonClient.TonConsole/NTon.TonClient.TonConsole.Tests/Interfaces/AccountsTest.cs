using NTon.Base.TLB.Currency;
using NTon.TLB.Cells;
using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests.Interfaces;

public class AccountsTest : BaseTonApiClientTest
{
    protected AccountsApiInterface ApiInterface { get; }
    public AccountsTest() => ApiInterface = Api.Accounts;

    [Fact]
    public async Task Accounts()
    {
        HttpHandler.SetupResponse("Accounts");
        IReadOnlyList<TonApiAccount> accounts = await ApiInterface.Accounts(new()
        {
            Addresses = [AssertSchema.Address]
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Post, "/v2/accounts/_bulk", "AccountIds");
        Assert.Single(accounts);
        AssertSchema.Account(accounts[0]);

        await ApiInterface.Accounts(new()
        {
            Addresses = [AssertSchema.Address],
            Currency = "USD"
        }, TestContext.Current.CancellationToken);
        AssertRequest(HttpMethod.Post, "/v2/accounts/_bulk?currency=USD", "AccountIds");
    }

    [Fact]
    public async Task Account()
    {
        HttpHandler.SetupResponse("Account");
        TonApiAccount account = await ApiInterface.Account(
            AssertSchema.Address,
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}");
        AssertSchema.Account(account);
    }

    [Fact]
    public async Task DnsBackResolve()
    {
        HttpHandler.SetupResponse("Domains");
        IReadOnlyList<string> domains = await ApiInterface.DnsBackResolve(
            AssertSchema.Address,
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/dns/backresolve");
        Assert.Single(domains);
        Assert.Equal("vasya.ton", domains[0]);
    }

    [Fact]
    public async Task JettonsBalances()
    {
        HttpHandler.SetupResponse("JettonsBalances");
        IReadOnlyList<JettonBalance> balances = await ApiInterface.JettonsBalances(new()
        {
            Address = AssertSchema.Address
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/jettons");
        Assert.Single(balances);
        AssertSchema.JettonBalance(balances[0]);

        await ApiInterface.JettonsBalances(new()
        {
            Address = AssertSchema.Address,
            Currencies = ["ton", "usd"],
            SupportedExtensions = ["custom_payload"]
        }, TestContext.Current.CancellationToken);
        AssertRequest(
            HttpMethod.Get,
            $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/jettons?currencies=ton%2cusd&supported_extensions=custom_payload"
        );
    }

    [Fact]
    public async Task JettonBalance()
    {
        HttpHandler.SetupResponse("JettonBalance");
        JettonBalance balance = await ApiInterface.JettonBalance(new()
        {
            Address = AssertSchema.Address,
            JettonAddress = AssertSchema.JettonAddress
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/jettons/{AssertSchema.JettonAddress.ToFriendlyString()}");
        AssertSchema.JettonBalance(balance);

        await ApiInterface.JettonBalance(new()
        {
            Address = AssertSchema.Address,
            JettonAddress = AssertSchema.JettonAddress,
            Currencies = ["ton", "usd"],
            SupportedExtensions = ["custom_payload"]
        }, TestContext.Current.CancellationToken);
        AssertRequest(
            HttpMethod.Get,
            $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/jettons/{AssertSchema.JettonAddress.ToFriendlyString()}?currencies=ton%2cusd&supported_extensions=custom_payload"
        );
    }

    [Fact]
    public async Task JettonsHistory()
    {
        HttpHandler.SetupResponse("AccountEvents");
        AccountEvents events = await ApiInterface.JettonsHistory(new()
        {
            Address = AssertSchema.Address,
            Limit = 100
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/jettons/history?limit=100");
        AssertSchema.AccountEvents(events);

        await ApiInterface.JettonsHistory(new()
        {
            Address = AssertSchema.Address,
            Limit = 100,
            AcceptLanguage = "ru-RU; q=0.5",
            BeforeLt = 1,
            StartDate = 2,
            EndDate = 3
        }, TestContext.Current.CancellationToken);
        AssertRequest(
            HttpMethod.Get,
            $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/jettons/history?limit=100&before_lt=1&start_date=2&end_date=3",
            headers: new()
            {
                { HttpExtensions.HeaderAcceptLanguage, "ru-RU; q=0.5" }
            }
        );
    }

    [Fact]
    public async Task JettonsHistoryById()
    {
        HttpHandler.SetupResponse("AccountEvents");
        AccountEvents events = await ApiInterface.JettonHistoryById(new()
        {
            Address = AssertSchema.Address,
            JettonAddress = AssertSchema.JettonAddress,
            Limit = 100
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/jettons/{AssertSchema.JettonAddress.ToFriendlyString()}/history?limit=100");
        AssertSchema.AccountEvents(events);

        await ApiInterface.JettonHistoryById(new()
        {
            Address = AssertSchema.Address,
            JettonAddress = AssertSchema.JettonAddress,
            Limit = 100,
            AcceptLanguage = "ru-RU; q=0.5",
            BeforeLt = 1,
            StartDate = 2,
            EndDate = 3
        }, TestContext.Current.CancellationToken);
        AssertRequest(
            HttpMethod.Get,
            $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/jettons/{AssertSchema.JettonAddress.ToFriendlyString()}/history?limit=100&before_lt=1&start_date=2&end_date=3",
            headers: new()
            {
                { HttpExtensions.HeaderAcceptLanguage, "ru-RU; q=0.5" }
            }
        );
    }

    [Fact]
    public async Task NftItems()
    {
        HttpHandler.SetupResponse("NftItems");
        IReadOnlyList<TonApiNftItem> items = await ApiInterface.NftItems(new()
        {
            Address = AssertSchema.Address
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/nfts");
        Assert.Single(items);
        AssertSchema.NftItem(items[0]);

        await ApiInterface.NftItems(new()
        {
            Address = AssertSchema.Address,
            Collection = AssertSchema.JettonAddress,
            Limit = 100,
            Offset = 50,
            IndirectOwnership = true
        }, TestContext.Current.CancellationToken);
        AssertRequest(HttpMethod.Get, $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/nfts?collection={AssertSchema.JettonAddress.ToFriendlyString()}&limit=100&offset=50&indirect_ownership=true");
    }

    [Fact]
    public async Task Events()
    {
        HttpHandler.SetupResponse("AccountEvents");
        AccountEvents events = await ApiInterface.Events(new()
        {
            Address = AssertSchema.Address,
            Limit = 100
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/events?limit=100");
        AssertSchema.AccountEvents(events);

        await ApiInterface.Events(new()
        {
            Address = AssertSchema.Address,
            Limit = 100,
            AcceptLanguage = "ru-RU; q=0.5",
            Initiator = true,
            SubjectOnly = false,
            BeforeLt = 1,
            StartDate = 2,
            EndDate = 3
        }, TestContext.Current.CancellationToken);
        AssertRequest(
            HttpMethod.Get,
            $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/events?limit=100&initiator=true&subject_only=false&before_lt=1&start_date=2&end_date=3",
            headers: new()
            {
                { HttpExtensions.HeaderAcceptLanguage, "ru-RU; q=0.5" }
            }
        );
    }

    [Fact]
    public async Task Event()
    {
        HttpHandler.SetupResponse("AccountEvent");
        AccountEvent @event = await ApiInterface.Event(new()
        {
            Address = AssertSchema.Address,
            EventId = AssertSchema.EventId
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/events/{AssertSchema.EventId}");
        AssertSchema.AccountEvent(@event);

        await ApiInterface.Event(new()
        {
            Address = AssertSchema.Address,
            EventId = AssertSchema.EventId,
            AcceptLanguage = "ru-RU; q=0.5",
            SubjectOnly = false
        }, TestContext.Current.CancellationToken);
        AssertRequest(
            HttpMethod.Get,
            $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/events/{AssertSchema.EventId}?subject_only=false",
            headers: new()
            {
                { HttpExtensions.HeaderAcceptLanguage, "ru-RU; q=0.5" }
            }
        );
    }

    [Fact]
    public async Task Traces()
    {
        HttpHandler.SetupResponse("AccountTraces");
        IReadOnlyList<TraceID> traces = await ApiInterface.Traces(new()
        {
            Address = AssertSchema.Address
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/traces");
        Assert.Single(traces);
        AssertSchema.TraceID(traces[0]);

        await ApiInterface.Traces(new()
        {
            Address = AssertSchema.Address,
            BeforeLt = 1,
            Limit = 2
        }, TestContext.Current.CancellationToken);
        AssertRequest(
            HttpMethod.Get,
            $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/traces?before_lt=1&limit=2"
        );
    }

    [Fact]
    public async Task Subscriptions()
    {
        HttpHandler.SetupResponse("Subscriptions");
        IReadOnlyList<Subscription> subscriptions = await ApiInterface.Subscriptions(
            AssertSchema.Address,
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/subscriptions");
        Assert.Single(subscriptions);
        AssertSchema.Subscription(subscriptions[0]);
    }

    [Fact]
    public async Task Reindex()
    {
        HttpHandler.SetupResponseData(string.Empty);
        await ApiInterface.Reindex(AssertSchema.Address, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Post, $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/reindex");
    }

    [Fact]
    public async Task Search()
    {
        string name = "blah_blah.ton";
        HttpHandler.SetupResponse("FoundAccounts");
        IReadOnlyList<FoundAccount> accounts = await ApiInterface.Search(
            name,
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, $"/v2/accounts/search?name={name}");
        Assert.Single(accounts);
        AssertSchema.FoundAccount(accounts[0]);
    }

    [Fact]
    public async Task DnsExpiring()
    {
        HttpHandler.SetupResponse("DnsExpiring");
        IReadOnlyList<DnsExpiringItem> items = await ApiInterface.DnsExpiring(new()
        {
            Address = AssertSchema.Address
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/dns/expiring");
        Assert.Single(items);
        AssertSchema.DnsExpiringItem(items[0]);

        await ApiInterface.DnsExpiring(new()
        {
            Address = AssertSchema.Address,
            Period = 10
        }, TestContext.Current.CancellationToken);
        AssertRequest(
            HttpMethod.Get,
            $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/dns/expiring?period=10"
        );
    }

    [Fact]
    public async Task PublicKey()
    {
        HttpHandler.SetupResponse("PublicKey");
        ReadOnlyMemory<byte> publicKey = await ApiInterface.PublicKey(
            AssertSchema.Address,
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/publickey");
        Assert.True(publicKey.Span.SequenceEqual(Convert.FromHexString("72c9ed6b62a6e2eba14a93b90462e7a367777beb8a38fb15b9f33844d22ce2ff")));
    }

    [Fact]
    public async Task Multisigs()
    {
        HttpHandler.SetupResponse("Multisigs");
        IReadOnlyList<Multisig> multisigs = await ApiInterface.Multisigs(
            AssertSchema.Address,
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/multisigs");
        Assert.Single(multisigs);
        AssertSchema.Multisig(multisigs[0]);
    }

    [Fact]
    public async Task Diff()
    {
        HttpHandler.SetupResponse("AccountDiff");
        Grams diff = await ApiInterface.Diff(new()
        {
            Address = AssertSchema.Address,
            StartDate = 1,
            EndDate = 2
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/diff?start_date=1&end_date=2");
        Assert.Equal(1000000000, diff);
    }

    [Fact]
    public async Task ExtraCurrencyHistoryById()
    {
        HttpHandler.SetupResponse("AccountEvents");
        AccountEvents events = await ApiInterface.ExtraCurrencyHistoryById(new()
        {
            Address = AssertSchema.Address,
            Id = 239,
            Limit = 100
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/extra-currency/239/history?limit=100");
        AssertSchema.AccountEvents(events);

        await ApiInterface.ExtraCurrencyHistoryById(new()
        {
            Address = AssertSchema.Address,
            Id = 239,
            Limit = 100,
            AcceptLanguage = "ru-RU; q=0.5",
            BeforeLt = 1,
            StartDate = 2,
            EndDate = 3
        }, TestContext.Current.CancellationToken);
        AssertRequest(
            HttpMethod.Get,
            $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/extra-currency/239/history?limit=100&before_lt=1&start_date=2&end_date=3",
            headers: new()
            {
                { HttpExtensions.HeaderAcceptLanguage, "ru-RU; q=0.5" }
            }
        );
    }

    [Fact]
    public async Task EmulateMessageToAccountEvent()
    {
        HttpHandler.SetupResponse("AccountEvent");
        AccountEvent @event = await ApiInterface.EmulateMessageToAccountEvent(new()
        {
            Address = AssertSchema.Address,
            BoC = Cell.Empty.ToBoC()
        }, TestContext.Current.CancellationToken);

        AssertRequest(
            HttpMethod.Post,
            $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/events/emulate",
            "BoC"
        );
        AssertSchema.AccountEvent(@event);

        await ApiInterface.EmulateMessageToAccountEvent(new()
        {
            Address = AssertSchema.Address,
            BoC = Cell.Empty.ToBoC(),
            AcceptLanguage = "ru-RU; q=0.5",
            IgnoreSignatureCheck = true
        }, TestContext.Current.CancellationToken);
        AssertRequest(
            HttpMethod.Post,
            $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/events/emulate?ignore_signature_check=true",
            "BoC",
            new()
            {
                { HttpExtensions.HeaderAcceptLanguage, "ru-RU; q=0.5" }
            }
        );
    }
}