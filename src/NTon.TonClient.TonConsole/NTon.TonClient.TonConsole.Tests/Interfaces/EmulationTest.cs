using NTon.Base.TLB.Currency;
using NTon.TLB.Cells;
using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests.Interfaces;

public class EmulationTest : BaseTonApiClientTest
{
    protected EmulationApiInterface ApiInterface { get; }
    public EmulationTest() => ApiInterface = Api.Emulation;

    [Fact]
    public async Task DecodeMessage()
    {
        HttpHandler.SetupResponse("DecodedMessage");
        DecodedMessage decodedMessage = await ApiInterface.DecodeMessage(
            Cell.Empty.ToBoC(),
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Post, "/v2/message/decode", "BoC");
        AssertSchema.DecodedMessage(decodedMessage);
    }

    [Fact]
    public async Task MessageToEvent()
    {
        HttpHandler.SetupResponse("Event");
        TonApiEvent @event = await ApiInterface.MessageToEvent(new()
        {
            BoC = Cell.Empty.ToBoC()
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Post, "/v2/events/emulate", "BoC");
        AssertSchema.Event(@event);

        await ApiInterface.MessageToEvent(new()
        {
            BoC = Cell.Empty.ToBoC(),
            IgnoreSignatureCheck = true,
            AcceptLanguage = "ru-RU; q=0.5"
        }, TestContext.Current.CancellationToken);
        AssertRequest(
            HttpMethod.Post,
            "/v2/events/emulate?ignore_signature_check=true",
            "BoC",
            headers: new()
            {
                { HttpExtensions.HeaderAcceptLanguage, "ru-RU; q=0.5" }
            }
        );
    }

    [Fact]
    public async Task MessageToTrace()
    {
        HttpHandler.SetupResponse("Trace");
        Trace trace = await ApiInterface.MessageToTrace(new()
        {
            BoC = Cell.Empty.ToBoC()
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Post, "/v2/traces/emulate", "BoC");
        AssertSchema.Trace(trace);

        await ApiInterface.MessageToTrace(new()
        {
            BoC = Cell.Empty.ToBoC(),
            IgnoreSignatureCheck = true
        }, TestContext.Current.CancellationToken);
        AssertRequest(
            HttpMethod.Post,
            "/v2/traces/emulate?ignore_signature_check=true",
            "BoC"
        );
    }

    [Fact]
    public async Task MessageToWallet()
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
        MessageConsequences messageConsequences = await ApiInterface.MessageToWallet(
            request,
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Post, "/v2/wallet/emulate", "EmulationBoc");
        AssertSchema.MessageConsequences(messageConsequences);

        await ApiInterface.MessageToWallet(request with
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

    [Fact]
    public async Task MessageToAccountEvent()
    {
        HttpHandler.SetupResponse("AccountEvent");
        AccountEvent @event = await ApiInterface.MessageToAccountEvent(new()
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

        await ApiInterface.MessageToAccountEvent(new()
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