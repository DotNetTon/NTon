using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

[JsonConverter(typeof(JsonStringEnumConverter<CodeCompiler>))]
public enum CodeCompiler
{
    FunC,
    Fift,
    Tact
}