using System.Text.Json.Serialization;
using NTon.Base.TLB.HashMaps;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.Config;

[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(JettonBridgeParamsV0), "jetton_bridge_params_v0")]
[JsonDerivedType(typeof(JettonBridgeParamsV1), "jetton_bridge_params_v1")]
public abstract record JettonBridgeParams : TLBSchema, IDeserializableTLBSchema<JettonBridgeParams>
{
    /// <summary>
    /// The blockchain addresses of the bridge contract, respectively.
    /// </summary>
    [JsonPropertyName("bridge_address")]
    public Address BridgeAddress { get; init; } = Address.Zero;

    /// <summary>
    /// The blockchain addresses of the bridge management contract (oracles multisig), respectively.
    /// </summary>
    [JsonPropertyName("oracles_address")]
    public Address OraclesAddress { get; init; } = Address.Zero;

    /// <summary>
    /// List of oracles in the form of a tree id->address.
    /// </summary>
    [JsonPropertyName("oracles")]
    public HashMapE<Hash, Hash> Oracles { get; } = new(Hash.BitsSize);

    /// <summary>
    /// This parameter is responsible for enabling/disabling separate bridge functions.
    /// </summary>
    [JsonPropertyName("state_flags")]
    public byte StateFlags { get; init; }

    /// <inheritdoc/>
    internal JettonBridgeParams() { }

    /// <inheritdoc/>
    internal JettonBridgeParams(ref CellSlice slice) : base(ref slice)
    {
        BridgeAddress = new(new Hash(ref slice), Workchain.Masterchain);
        OraclesAddress = new(new Hash(ref slice), Workchain.Masterchain);
        Oracles.Deserialize(ref slice);
        StateFlags = slice.LoadUInt8();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(BridgeAddress.Hash);
        builder.StoreSchema(OraclesAddress.Hash);
        builder.StoreSchema(Oracles);
        builder.StoreUInt8(StateFlags);
    }
    public static JettonBridgeParams Deserialize(ref CellSlice slice)
    {
        byte opCode = slice.LoadUInt8();

        return opCode switch
        {
            JettonBridgeParamsV0.OpCode => new JettonBridgeParamsV0(ref slice),
            JettonBridgeParamsV1.OpCode => new JettonBridgeParamsV1(ref slice),
            _ => throw OpCodeTLBSchemaExtensions.OpCodeInvalidException(
                [
                    JettonBridgeParamsV0.OpCode,
                    JettonBridgeParamsV1.OpCode
                ],
                opCode,
                ref slice
            )
        };
    }
}