using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/TrustType</remarks>
[JsonConverter(typeof(JsonStringEnumConverter<TrustType>))]
public enum TrustType
{
    None,
    BlackList,
    GrayList,
    WhiteList
}