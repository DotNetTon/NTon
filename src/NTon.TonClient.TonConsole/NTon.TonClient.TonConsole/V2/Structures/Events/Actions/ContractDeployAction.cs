using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/ContractDeployAction</remarks>
public readonly record struct ContractDeployAction
{
    [JsonPropertyName("address")]
    public Address Address { get; init; }

    [JsonPropertyName("interfaces")]
    public IReadOnlyList<string> Interfaces { get; init; }
}