using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("msg_export_deq$1100 out_msg:^MsgEnvelope import_block_lt:uint63 = OutMsg")]
public record MsgExportDeq : OutMsg
{
    internal const byte OpCode = 0b1100;

    [JsonPropertyName("out_msg")]
    public required MsgEnvelope OutMessage { get; init; }

    [JsonPropertyName("import_block_lt")]
    public ulong ImportBlockLt { get; init; }

    /// <inheritdoc/>
    public MsgExportDeq() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal MsgExportDeq(ref CellSlice slice) : base(ref slice)
    {
        OutMessage = slice.LoadRef<MsgEnvelope>();
        ImportBlockLt = slice.LoadUInt64(63);
    }
    public override int GetPayloadSize() => 67;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 4); // msg_export_deq$1100
        builder.StoreRefSchema(OutMessage);
        builder.StoreUInt64(ImportBlockLt, 63);
    }
}