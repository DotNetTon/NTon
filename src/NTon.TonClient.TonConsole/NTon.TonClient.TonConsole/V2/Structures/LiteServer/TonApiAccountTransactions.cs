using System.Text.Json.Serialization;
using NTon.TLB.Cells.Bag;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

public readonly record struct TonApiAccountTransactions
{
    [JsonPropertyName("ids")]
    public IReadOnlyList<TonApiBlockIdExt> Ids { get; init; }

    [BytesJsonConverter<BoC>(BytesEncoding.Hex)]
    [JsonPropertyName("transactions")]
    public BoC Transactions { get; init; }
}