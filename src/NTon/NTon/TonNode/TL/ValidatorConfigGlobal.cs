using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("validator.config.global " +
    "zero_state:tonNode.blockIdExt " +
    "init_block:tonNode.blockIdExt " +
    "hardforks:(vector tonNode.blockIdExt) " +
    "= validator.config.Global"
)]
public record ValidatorConfigGlobal : TLSchema<ValidatorConfigGlobal>, IDeserializableTLSchema
{
    [JsonPropertyName("zero_state")]
    public required TonNodeBlockIdExt ZeroState { get; init; }

    [JsonPropertyName("init_block")]
    public required TonNodeBlockIdExt InitBlock { get; init; }

    [JsonPropertyName("hardforks")]
    public IReadOnlyList<TonNodeBlockIdExt> Hardforks { get; init; } = [];

    /// <inheritdoc/>
    public ValidatorConfigGlobal() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ValidatorConfigGlobal(ref TLReader reader)
    {
        ZeroState = new(ref reader);
        InitBlock = new(ref reader);
        Hardforks = reader.ReadSchemas<TonNodeBlockIdExt>();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            ZeroState.GetPayloadSize(false) +
            InitBlock.GetPayloadSize(false) +
            ITLSchema.GetPayloadSize(Hardforks, false);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(ZeroState, false);
        writer.WriteSchema(InitBlock, false);
        writer.WriteSchemas(Hardforks, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new ValidatorConfigGlobal(ref reader);
}