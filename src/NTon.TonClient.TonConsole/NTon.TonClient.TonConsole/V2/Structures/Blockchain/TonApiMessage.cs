using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Json;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/Message</remarks>
public readonly record struct TonApiMessage
{
    /// <inheritdoc cref="Base.TLB.Messages.Bounce"/>
    [JsonPropertyName("bounce")]
    public bool Bounce { get; init; }

    /// <inheritdoc cref="IntMsgInfo.Bounced"/>
    [JsonPropertyName("bounced")]
    public bool Bounced { get; init; }

    /// <inheritdoc cref="IntMsgInfo.CreatedAt"/>
    [JsonPropertyName("created_at")]
    public uint CreatedAt { get; init; }

    /// <inheritdoc cref="IntMsgInfo.CreatedLt"/>
    [JsonPropertyName("created_lt")]
    public ulong CreatedLt { get; init; }

    [JsonPropertyName("decoded_body")]
    public IReadOnlyDictionary<string, object>? DecodedBody { get; init; }

    [JsonPropertyName("decoded_op_name")]
    public string? DecodedOpName { get; init; }

    /// <inheritdoc cref="IntMsgInfo.Destination"/>
    [JsonPropertyName("destination")]
    public TonApiAccountAddress? Destination { get; init; }

    /// <inheritdoc cref="IntMsgInfo.FwdFee"/>
    [JsonPropertyName("fwd_fee")]
    public Grams FwdFee { get; init; }

    [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
    [JsonPropertyName("hash")]
    public Hash Hash { get; init; }

    /// <inheritdoc cref="IntMsgInfo.IhrDisabled"/>
    [JsonPropertyName("ihr_disabled")]
    public bool IhrDisabled { get; init; }

    /// <inheritdoc cref="IntMsgInfo.IhrFee"/>
    [JsonPropertyName("ihr_fee")]
    public Grams IhrFee { get; init; }

    /// <inheritdoc cref="ExtInMsgInfo.ImportFee"/>
    [JsonPropertyName("import_fee")]
    public Grams ImportFee { get; init; }

    /// <inheritdoc cref="IMessage.Init"/>
    [JsonPropertyName("init")]
    public TonApiStateInit? StateInit { get; init; }

    [JsonPropertyName("msg_type")]
    public MsgType MsgType { get; init; }

    [JsonConverter(typeof(HexNumberJsonConverter<uint>))]
    [JsonPropertyName("op_code")]
    public uint? OpCode { get; init; }

    /// <summary>
    /// The <see cref="TLB.Cells.Bag.BoC">BoC</see> with raw message <see cref="IMessage.Body">body</see>.
    /// </summary>
    [BytesJsonConverter<ByteArray>(BytesEncoding.Hex)]
    [JsonPropertyName("raw_body")]
    public ByteArray RawBody { get; init; }

    /// <inheritdoc cref="IntMsgInfo.Source"/>
    [JsonPropertyName("source")]
    public TonApiAccountAddress? Source { get; init; }

    /// <inheritdoc cref="IntMsgInfo.Value"/>
    [JsonPropertyName("value")]
    public Grams Value { get; init; }

    /// <inheritdoc cref="IntMsgInfo.Value"/>
    [JsonPropertyName("value_extra")]
    public IReadOnlyList<ExtraCurrency> ValueExtra { get; init; }
}