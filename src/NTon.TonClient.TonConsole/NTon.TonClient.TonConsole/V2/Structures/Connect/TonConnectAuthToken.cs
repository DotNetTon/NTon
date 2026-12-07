using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// An auth token.
/// </summary>
internal readonly struct TonConnectAuthToken
{
    [JsonPropertyName("token")]
    public ByteArray Token { get; init; }
}