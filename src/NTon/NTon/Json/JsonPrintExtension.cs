using System.Text.Json;

namespace NTon.Json;

public static class JsonPrintExtension
{
    private static readonly JsonSerializerOptions IndentedSerializerOptions = new() { WriteIndented = true };
    public static string AsJson<T>(this T obj, bool pretty = true)
        => JsonSerializer.Serialize(obj, pretty ? IndentedSerializerOptions : null);
    public static void PrintAsJson<T>(this T obj, bool pretty = true)
        => Console.WriteLine(obj.AsJson(pretty));
}