using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/DomainRenewAction</remarks>
public readonly record struct DomainRenewAction
{
    [JsonPropertyName("contract_address")]
    public Address ContractAddress { get; init; }

    [JsonPropertyName("domain")]
    public string Domain { get; init; }

    [JsonPropertyName("renewer")]
    public TonApiAccountAddress Renewer { get; init; }
}