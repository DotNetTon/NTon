using Microsoft.AspNetCore.Http;

namespace NTon.TonNode.HttpApi;

public class HttpApiException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
    public HttpApiException(string message) : this(StatusCodes.Status400BadRequest, message) { }
}