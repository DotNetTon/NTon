using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

/// <summary>
/// Information about the out message queue.
/// </summary>
//[TLBSchema("_ out_queue:OutMsgQueue proc_info:ProcessedInfo ihr_pending:IhrPendingInfo = OutMsgQueueInfo")]
[TLBSchema("_ out_queue:OutMsgQueue proc_info:ProcessedInfo extra:(Maybe OutMsgQueueExtra) = OutMsgQueueInfo")]
public record OutMsgQueueInfo : TLBSchema, IDeserializableTLBSchema<OutMsgQueueInfo>
{
    [JsonPropertyName("out_queue")]
    public OutMsgQueue OutQueue { get; init; } = OutMsgQueue.Empty;

    [JsonPropertyName("proc_info")]
    public ProcessedInfo ProcInfo { get; init; } = ProcessedInfo.Empty;

    [JsonPropertyName("extra")]
    public OutMsgQueueExtra? Extra { get; init; }

    /// <inheritdoc/>
    public OutMsgQueueInfo() { }

    /// <inheritdoc/>
    public OutMsgQueueInfo(ref CellSlice slice) : base(ref slice)
    {
        OutQueue = new(ref slice);
        ProcInfo = new(ref slice);
        Extra = slice.LoadMaybe<OutMsgQueueExtra>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(OutQueue);
        builder.StoreSchema(ProcInfo);
        builder.StoreMaybe(Extra);
    }
    public static OutMsgQueueInfo Deserialize(ref CellSlice slice) => new(ref slice);
}