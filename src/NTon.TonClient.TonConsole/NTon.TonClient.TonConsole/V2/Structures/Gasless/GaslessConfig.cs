using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A gasless config.
/// </summary>
/// <remarks>Schema name: #/components/schemas/GaslessConfig</remarks>
public readonly record struct GaslessConfig
{
    /// <summary>
    /// The list of Jettons, any of them can be used to pay for gas.
    /// </summary>
    [JsonPropertyName("gas_jettons")]
    public IReadOnlyList<Jetton> GasJettons { get; init; }

    /// <summary>
    /// Sending excess to this address decreases the commission of a gasless transfer.
    /// </summary>
    [JsonPropertyName("relay_address")]
    public Address RelayAddress { get; init; }
    public readonly record struct Jetton
    {
        [JsonPropertyName("master_id")]
        public Address MasterId { get; init; }
    }
}