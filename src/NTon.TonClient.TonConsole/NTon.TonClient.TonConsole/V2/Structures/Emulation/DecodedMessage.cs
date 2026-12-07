using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A decoded message.
/// </summary>
/// <remarks>Schema name: #/components/schemas/DecodedMessage</remarks>
public readonly record struct DecodedMessage
{
    [JsonPropertyName("destination")]
    public TonApiAccountAddress Destination { get; init; }

    [JsonPropertyName("destination_wallet_version")]
    public string DestinationWalletVersion { get; init; }

    [JsonPropertyName("ext_in_msg_decoded")]
    public ExtInMsgDecoded? ExtInMsgDecoded { get; init; }
}