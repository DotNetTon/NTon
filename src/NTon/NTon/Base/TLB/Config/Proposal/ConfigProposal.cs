using System.Text.Json.Serialization;
using NTon.Base.TLB.Stack;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("cfg_proposal#f3 " +
    "param_id:int32 " +
    "param_value:(Maybe ^Cell) " +
    "if_hash_equal:(Maybe uint256) " +
    "= ConfigProposal"
)]
public record ConfigProposal :
    TLBSchema,
    IDeserializableTLBSchema<ConfigProposal>,
    IDeserializableVmStackSchema<ConfigProposal>
{
    internal const byte OpCode = 0xF3;

    [JsonPropertyName("param_id")]
    public int ParamId { get; init; }

    [JsonPropertyName("param_value")]
    public ITLBSchema? ParamValue { get; init; }

    [JsonPropertyName("if_hash_equal")]
    public Hash? IfHashEqual { get; init; }

    /// <inheritdoc/>
    public ConfigProposal() { }

    /// <inheritdoc/>
    public ConfigProposal(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(), ref slice);

        ParamId = slice.LoadInt32();
        ParamValue = slice.LoadMaybeRef<Any>();
        IfHashEqual = slice.LoadMaybe<Hash>();
    }

    /// <inheritdoc cref="VmStackSchema(ref VmStackReader)"/>
    public ConfigProposal(ref VmStackReader reader)
    {
        ParamId = reader.LoadInteger<int>();
        ParamValue = reader.LoadTLBSchema<Any>();
        IfHashEqual = reader.LoadHash();
    }
    public override int GetPayloadSize() => 297;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreInt32(ParamId);
        builder.StoreMaybeRef(ParamValue);
        builder.StoreMaybe(IfHashEqual);
    }
    public void Serialize(ref VmStackWriter writer)
    {
        writer.StoreInteger(ParamId);
        writer.StoreCell(ParamValue);
        writer.StoreMaybeHash(IfHashEqual);
    }
    public static ConfigProposal Deserialize(ref CellSlice slice) => new(ref slice);
    public static ConfigProposal Deserialize(ref VmStackReader reader) => new(ref reader);
}