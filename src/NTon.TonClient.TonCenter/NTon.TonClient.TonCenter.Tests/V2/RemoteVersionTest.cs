using System.Net;
using System.Security.Authentication;

namespace NTon.TonClient.TonCenter.Tests.V2;

public class RemoteVersionTest
{
    private const string OpenApiUrl = "https://toncenter.com/api/v2/openapi.json";

    [Fact]
    public async Task Version()
    {
        using HttpClient client = new(new HttpClientHandler
        {
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
            SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13,
            UseCookies = false,
            AllowAutoRedirect = false
        })
        {
            Timeout = TimeSpan.FromSeconds(5),
        };
        using HttpResponseMessage response = await client.GetAsync(
            OpenApiUrl,
            TestContext.Current.CancellationToken
        );

        response.EnsureSuccessStatusCode();

        byte[] json = await response.Content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken);

        /*Assert.Equal(
            Hash.FromHex("190DF15526429D51C7F0FB952F8C89EAE88EEB3BB47FDB0AF47FF9ABCA01B00F"),
            Hash.FromSha256Hash(json)
        );*/
    }
}