using System.Text.Json.Serialization;
using NTon.Base.TLB.Config;
using NTon.TLB.Cells.Bag;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/BlockchainConfig</remarks>
internal readonly struct TonApiBlockchainConfig
{
    public ConfigParams Params { get; init; }

    [BytesJsonConverter<BoC>(BytesEncoding.Hex)]
    [JsonPropertyName("raw")]
    public BoC Raw
    {
        get;
        init
        {
            field = value;
            Params = field.RootCells[0].Load<ConfigParams>();
        }
    }
}