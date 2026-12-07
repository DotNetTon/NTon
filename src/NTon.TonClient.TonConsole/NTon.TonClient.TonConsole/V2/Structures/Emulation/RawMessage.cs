using System.Text.Json.Serialization;
using NTon.Base.TLB.Messages;
using NTon.Json;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

public readonly record struct RawMessage
{
    /// <summary>
    /// The <see cref="TLB.Cells.Bag.BoC">BoC</see> with raw <see cref="IMessage">message</see>.
    /// </summary>
    [BytesJsonConverter<ByteArray>(BytesEncoding.Hex)]
    [JsonPropertyName("boc")]
    public ByteArray Boc { get; init; }

    [JsonPropertyName("decoded_body")]
    public IReadOnlyDictionary<string, object>? DecodedBody { get; init; }

    [JsonPropertyName("decoded_op_name")]
    public string? DecodedOpCodeName { get; init; }

    [JsonConverter(typeof(HexNumberJsonConverter<uint>))]
    [JsonPropertyName("op_code")]
    public uint? OpCode { get; init; }
}