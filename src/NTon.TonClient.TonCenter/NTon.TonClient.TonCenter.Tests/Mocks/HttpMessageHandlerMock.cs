using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NTon.TonClient.TonCenter.Tests.Mocks;

public class HttpMessageHandlerMock : HttpMessageHandler
{
    private const string ContentType = "application/json";
    private static readonly JsonSerializerOptions JsonSettings = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };
    public HttpRequestMessage? LastRequest { get; private set; }
    private string? _responseData;
    private HttpStatusCode _statusCode = HttpStatusCode.OK;
    private string _contentType = ContentType;
    public void SetupResponseData(
        string responseData,
        HttpStatusCode statusCode = HttpStatusCode.OK,
        string contentType = ContentType
    )
    {
        _responseData = responseData;
        _statusCode = statusCode;
        _contentType = contentType;
    }
    public void SetupResponse(string resourceName, HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        object resource = Properties.Resources.ResourceManager.GetObject(resourceName)
            ?? throw new InvalidOperationException($"Resource '{resourceName}' is not set.");

        if (resource is not byte[] bytesArray)
            throw new InvalidOperationException($"Resource '{resourceName}' is invalid. File resource needed.");

        SetupResponseData(Encoding.UTF8.GetString(bytesArray), statusCode);
    }
    internal void SetupError(TonCenterResponse response, HttpStatusCode statusCode)
        => SetupResponseData(JsonSerializer.Serialize(response, JsonSettings), statusCode);
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        LastRequest = request;

        if (request.RequestUri == null)
            throw new HttpRequestException("RequestUri is null.");

        if (_responseData == null)
            throw new InvalidOperationException("Resource name for response is not set.");

        return Task.FromResult<HttpResponseMessage>(new()
        {
            StatusCode = _statusCode,
            Content = new StringContent(_responseData, Encoding.UTF8, _contentType)
        });
    }
}