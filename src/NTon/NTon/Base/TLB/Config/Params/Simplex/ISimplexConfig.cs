using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.Config;

[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(SimplexConfigV1), "simplex_config")]
[JsonDerivedType(typeof(SimplexConfigV2), "simplex_config_v2")]
public interface ISimplexConfig : IDeserializableTLBSchema<ISimplexConfig>
{
    /// <summary>
    /// A general field that can be used to set various binary parameters.
    /// </summary>
    [JsonPropertyName("flags")]
    byte Flags { get; }

    /// <summary>
    /// Whether the QUIC transport is used instead of RLDP2.
    /// </summary>
    [JsonPropertyName("use_quic")]
    bool UseQuic { get; }

    /// <summary>
    /// Number of consecutive slots assigned to one leader.
    /// </summary>
    [JsonPropertyName("slots_per_leader_window")]
    uint SlotsPerLeaderWindow { get; }
    static ISimplexConfig IDeserializableTLBSchema<ISimplexConfig>.Deserialize(ref CellSlice slice)
    {
        byte opCode = slice.LoadUInt8();

        return opCode switch
        {
            SimplexConfigV1.OpCode => new SimplexConfigV1(ref slice),
            SimplexConfigV2.OpCode => new SimplexConfigV2(ref slice),
            _ => throw OpCodeTLBSchemaExtensions.OpCodeInvalidException(
                [
                    SimplexConfigV1.OpCode,
                    SimplexConfigV2.OpCode
                ],
                opCode,
                ref slice
            )
        };
    }
}