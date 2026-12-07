using System.Text.Json.Serialization;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

public readonly record struct TonApiTransactionId
{
    [JsonPropertyName("mode")]
    public ListBlockTransactionsMode Mode { get; init; }

    [JsonPropertyName("account")]
    public Address? Account { get; init; }

    [JsonPropertyName("lt")]
    public ulong? Lt { get; init; }

    [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
    [JsonPropertyName("hash")]
    public Hash? Hash { get; init; }
}