using System.Text.Json.Serialization;
using NTon.Base.TLB.Stack;
using NTon.TLB.Cells;

namespace NTon.TonClient.TonCenter.V2;

public class TvmStackCellSlice : ITvmStackRecord
{
    public TvmStackRecordType Type => TvmStackRecordType.Slice;
    object ITvmStackRecord.Value => Cell;

    [JsonPropertyName("bytes")]
    public required Cell Cell { get; init; }
    public IVmStackValue ToVmStackValue() => new VmValueCellSlice(Cell);
}