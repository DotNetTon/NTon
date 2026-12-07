using System.Text.Json.Serialization;
using NTon.TLB.Cells.Bag;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A signed gasless transaction message.
/// </summary>
/// <remarks>Schema name: #/components/requestBodies/GaslessSend</remarks>
public readonly record struct GaslessSend
{
    [BytesJsonConverter<BoC>(BytesEncoding.Hex)]
    [JsonPropertyName("boc")]
    public BoC BoC { get; init; }

    [BytesJsonConverter<ByteArray>(BytesEncoding.Hex)]
    [JsonPropertyName("wallet_public_key")]
    public ByteArray WalletPublicKey { get; init; }
}