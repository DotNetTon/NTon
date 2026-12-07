using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("msg_export_deq_short$1101 " +
    "msg_env_hash:bits256 " +
    "next_workchain:int32 " +
    "next_addr_pfx:uint64 " +
    "import_block_lt:uint64 " +
    "= OutMsg"
)]
public record MsgExportDeqShort : OutMsg
{
    internal const byte OpCode = 0b1101;

    [JsonPropertyName("msg_env_hash")]
    public Hash MsgEnvHash { get; init; } = Hash.Zero;

    [JsonPropertyName("next_workchain")]
    public Workchain NextWorkchain { get; init; }

    [JsonPropertyName("next_addr_pfx")]
    public ulong NextAddrPrefix { get; init; }

    [JsonPropertyName("import_block_lt")]
    public ulong ImportBlockLt { get; init; }

    /// <inheritdoc/>
    public MsgExportDeqShort() { }

    /// <inheritdoc/>
    internal MsgExportDeqShort(ref CellSlice slice) : base(ref slice)
    {
        MsgEnvHash = new(ref slice);
        NextWorkchain = (Workchain)slice.LoadInt32();
        NextAddrPrefix = slice.LoadUInt64();
        ImportBlockLt = slice.LoadUInt64();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 4); // msg_export_deq_short$1101
        builder.StoreSchema(MsgEnvHash);
        builder.StoreInt32((int)NextWorkchain);
        builder.StoreUInt64(NextAddrPrefix);
        builder.StoreUInt64(ImportBlockLt);
    }
}