using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

public readonly record struct ExtInMsgDecoded
{
    [JsonPropertyName("wallet_highload_v2")]
    public DecodedWalletHighloadV2? WalletHighloadV2 { get; init; }

    [JsonPropertyName("wallet_v3")]
    public DecodedWalletV3? WalletV3 { get; init; }

    [JsonPropertyName("wallet_v4")]
    public DecodedWalletV4? WalletV4 { get; init; }

    [JsonPropertyName("wallet_v5")]
    public DecodedWalletV5? WalletV5 { get; init; }
}