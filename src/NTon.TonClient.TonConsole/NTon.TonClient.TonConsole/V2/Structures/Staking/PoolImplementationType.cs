using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/PoolImplementationType</remarks>
[JsonConverter(typeof(JsonStringEnumConverter<PoolImplementationType>))]
public enum PoolImplementationType
{
    Whales,
    Tf,
    LiquidTF
}