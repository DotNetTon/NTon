using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

internal readonly struct StorageProviders
{
    [JsonPropertyName("providers")]
    public IReadOnlyList<StorageProvider> List { get; init; }
}