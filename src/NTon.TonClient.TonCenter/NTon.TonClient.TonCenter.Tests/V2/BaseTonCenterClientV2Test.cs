using NTon.TonClient.TonCenter.V2;

namespace NTon.TonClient.TonCenter.Tests.V2;

public class BaseTonCenterClientV2Test : BaseTonCenterClientTest<TonCenterClient>
{
    protected override TonCenterClient CreateApiInstance(
        HttpMessageHandler handler,
        NetworkType networkType,
        string apiKey
    ) => new(handler, networkType, apiKey);
}