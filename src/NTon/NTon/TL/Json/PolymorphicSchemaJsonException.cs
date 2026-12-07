using System.Text.Json;

namespace NTon.TL.Json;

public class PolymorphicSchemaJsonException(IEnumerable<string> expected, string actual)
    : JsonException($"Invalid prefix: [{string.Join(", ", expected)}] expected, actual '{actual}'.");