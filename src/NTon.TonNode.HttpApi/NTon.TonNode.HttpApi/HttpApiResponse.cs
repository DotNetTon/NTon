using System.Text.Json.Serialization;
using NTon.TonClient.JsonRpc;

namespace NTon.TonNode.HttpApi;

public readonly struct HttpApiResponse
{
    [JsonPropertyName("success")]
    public bool Success { get; init; }

    [JsonPropertyName("result")]
    public object? Result { get; init; }

    [JsonPropertyName("error")]
    public JsonRpcError? Error { get; init; }
}