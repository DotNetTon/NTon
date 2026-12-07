using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.getPersistentStateSizeV2 state:tonNode.persistentStateIdV2 = tonNode.PersistentStateSize")]
public record GetPersistentStateSizeV2 :
    TLSchema<GetPersistentStateSizeV2>,
    ITonNodeTLSchema,
    IDeserializableTLSchema
{
    [JsonPropertyName("state")]
    public required PersistentStateIdV2 State { get; init; }

    /// <inheritdoc/>
    public GetPersistentStateSizeV2() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public GetPersistentStateSizeV2(ref TLReader reader) => State = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + State.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(State, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader)
        => new GetPersistentStateSizeV2(ref reader);
}