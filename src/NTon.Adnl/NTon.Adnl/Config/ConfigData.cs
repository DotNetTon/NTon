using System.Text.Json.Serialization;
using NTon.Adnl.DHT.TL;
using NTon.Adnl.TL;
using NTon.TonNode.TL;

namespace NTon.Adnl.Config;

internal readonly record struct ConfigData
{
    [JsonPropertyName("@type")]
    public string Type { get; init; }

    [JsonPropertyName("dht")]
    public DhtConfigGlobal? Dht { get; init; }

    [JsonPropertyName("liteservers")]
    public List<LiteServerAddress>? LiteServers { get; init; }

    [JsonPropertyName("validator")]
    public ValidatorConfigGlobal? Validator { get; init; }
}