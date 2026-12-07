using System.Text.Json.Serialization;
using NTon.Base.TLB.Stack;
using NTon.TLB.Cells;

namespace NTon.TonClient.TonCenter.V2;

public class TvmStackCell : ITvmStackRecord
{
    TvmStackRecordType ITvmStackRecord.Type => TvmStackRecordType.Cell;
    object ITvmStackRecord.Value => Cell;

    [JsonPropertyName("bytes")]
    public required Cell Cell { get; init; }

    [JsonPropertyName("object")]
    public CellObject? Object { get; init; }
    public IVmStackValue ToVmStackValue() => new VmValueCell(Cell);
}