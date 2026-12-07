using NTon.TLB.Cells;
using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests.Interfaces;

public class EventsTest : BaseTonApiClientTest
{
    protected EventsApiInterface ApiInterface { get; }
    public EventsTest() => ApiInterface = Api.Events;

    [Fact]
    public async Task Trace()
    {
        HttpHandler.SetupResponse("Event");
        TonApiEvent @event = await ApiInterface.Event(new()
        {
            EventId = AssertSchema.EventId
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/events/{AssertSchema.EventId}");
        AssertSchema.Event(@event);

        await ApiInterface.Event(new()
        {
            EventId = AssertSchema.EventId,
            AcceptLanguage = "ru-RU; q=0.5"
        }, TestContext.Current.CancellationToken);
        AssertRequest(
            HttpMethod.Get,
            $"/v2/events/{AssertSchema.EventId}",
            headers: new()
            {
                { HttpExtensions.HeaderAcceptLanguage, "ru-RU; q=0.5" }
            }
        );
    }

    [Fact]
    public async Task EmulateMessageToEvent()
    {
        HttpHandler.SetupResponse("Event");
        TonApiEvent @event = await ApiInterface.EmulateMessageToEvent(new()
        {
            BoC = Cell.Empty.ToBoC()
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Post, "/v2/events/emulate", "BoC");
        AssertSchema.Event(@event);

        await ApiInterface.EmulateMessageToEvent(new()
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
}