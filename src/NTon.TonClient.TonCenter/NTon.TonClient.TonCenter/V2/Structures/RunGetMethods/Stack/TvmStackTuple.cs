using System.Text.Json.Serialization;
using NTon.Base.TLB.Stack;

namespace NTon.TonClient.TonCenter.V2;

public class TvmStackTuple : ITvmStackRecord
{
    public TvmStackRecordType Type => TvmStackRecordType.List;
    object ITvmStackRecord.Value => Elements;

    [JsonPropertyName("elements")]
    public required IReadOnlyList<ITvmStackRecord> Elements { get; init; }
    public IVmStackValue ToVmStackValue() => Elements?.Count > 0
        ? new VmValueTuple(Elements.Select(x => x.ToVmStackValue()))
        : VmValueNull.Instance;
}