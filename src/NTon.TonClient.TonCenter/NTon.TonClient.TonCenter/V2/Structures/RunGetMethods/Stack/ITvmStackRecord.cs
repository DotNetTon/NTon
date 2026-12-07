using System.Text.Json.Serialization;
using NTon.Base.TLB.Stack;

namespace NTon.TonClient.TonCenter.V2;

[JsonConverter(typeof(TvmStackRecordConverter))]
public interface ITvmStackRecord
{
    [JsonIgnore]
    TvmStackRecordType Type { get; }
    object Value { get; }
    IVmStackValue ToVmStackValue();
    public static ITvmStackRecord CreateFromVmStackValue(IVmStackValue value)
    {
        return value switch
        {
            VmValueTinyInt valueTinyInt => new TvmStackNum { Value = valueTinyInt.Value },
            VmValueInt valueInt => new TvmStackNum { Value = valueInt.Value },
            VmValueCell valueCell => new TvmStackCell { Cell = valueCell.Cell },
            VmValueCellSlice valueCellSlice => new TvmStackCellSlice { Cell = valueCellSlice.GetSliceAsCell() },
            VmValueTuple valueTuple => new TvmStackTuple { Elements = valueTuple.Select(CreateFromVmStackValue).ToArray() },
            _ => throw new NotSupportedException($"Unsupported stack value type {value.GetType().Name}."),
        };
    }
}