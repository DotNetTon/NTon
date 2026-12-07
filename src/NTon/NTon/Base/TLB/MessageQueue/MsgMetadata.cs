using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Messages;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("msg_metadata#0 depth:uint32 initiator_addr:MsgAddressInt initiator_lt:uint64 = MsgMetadata")]
public record MsgMetadata : TLBSchema, IDeserializableTLBSchema<MsgMetadata>
{
    internal const byte OpCode = 0x0;

    [JsonPropertyName("depth")]
    public uint Depth { get; init; }

    [JsonPropertyName("initiator_addr")]
    public required MsgAddressInt InitiatorAddr { get; init; }

    [JsonPropertyName("initiator_lt")]
    public ulong InitiatorLt { get; init; }

    /// <inheritdoc/>
    public MsgMetadata() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal MsgMetadata(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(4), ref slice);

        Depth = slice.LoadUInt32();
        InitiatorAddr = slice.Load<MsgAddressInt>();
        InitiatorLt = slice.LoadUInt64();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 4);
        builder.StoreUInt32(Depth);
        builder.StoreSchema(InitiatorAddr);
        builder.StoreUInt64(InitiatorLt);
    }
    public static MsgMetadata Deserialize(ref CellSlice slice) => new(ref slice);
}