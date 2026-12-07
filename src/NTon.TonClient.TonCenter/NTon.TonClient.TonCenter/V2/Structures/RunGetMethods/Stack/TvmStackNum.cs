using System.Text.Json.Serialization;
using MissingValues;
using NTon.Base.TLB.Stack;

namespace NTon.TonClient.TonCenter.V2;

[JsonConverter(typeof(TvmStackNumJsonConverter))]
public class TvmStackNum : ITvmStackRecord
{
    TvmStackRecordType ITvmStackRecord.Type => TvmStackRecordType.Num;
    object ITvmStackRecord.Value => Value;
    public Int256 Value { get; init; }
    public IVmStackValue ToVmStackValue() => IVmStackValueInteger.CreateStackValue(Value);
}