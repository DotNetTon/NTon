using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

[JsonConverter(typeof(JsonStringEnumConverter<TvmStackRecordType>))]
public enum TvmStackRecordType
{
    Cell,
    Num,
    Nan,
    Null,
    Tuple
}