using System.Text.Json.Serialization;
using NTon.TLB.Cells.Bag;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/requestBodies/InternalMessages</remarks>
internal readonly struct GaslessInternalMessages
{
    [JsonPropertyName("messages")]
    public IEnumerable<BoCStruct> Messages { get; init; }

    /// <summary>
    /// The account address.
    /// </summary>
    [JsonPropertyName("wallet_address")]
    public IAddress WalletAddress { get; init; }

    [BytesJsonConverter<ByteArray>(BytesEncoding.Hex)]
    [JsonPropertyName("wallet_public_key")]
    public ByteArray WalletPublicKey { get; init; }
    public GaslessInternalMessages(GaslessEstimateRequest request)
    {
        Messages = request.BoCs.Select(boc => new BoCStruct { BoC = boc });
        WalletAddress = request.WalletAddress;
        WalletPublicKey = request.WalletPublicKey;
    }
    internal readonly struct BoCStruct
    {
        [BytesJsonConverter<BoC>(BytesEncoding.Hex)]
        [JsonPropertyName("boc")]
        public BoC BoC { get; init; }
    }
}