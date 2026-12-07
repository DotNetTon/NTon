using System.Text.Json.Serialization;
using NTon.TonClient.JsonRpc;

namespace NTon.TonClient.TonStream;

internal readonly struct TonStreamApiResponse<TResult>
{
    [JsonPropertyName("success")]
    public bool Success { get; init; }

    [JsonPropertyName("result")]
    public TResult? Result { get; init; }

    [JsonPropertyName("error")]
    public JsonRpcError? Error { get; init; }
}