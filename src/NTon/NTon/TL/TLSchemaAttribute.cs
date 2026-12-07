using System.Text;
using System.Text.RegularExpressions;
using Force.Crc32;

namespace NTon.TL;

/// <summary>
/// Represents a metadata of a <see cref="ITLSchema"/>.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, Inherited = false)]
public partial class TLSchemaAttribute : Attribute
{
    /// <summary>
    /// The string representation of a TL schema.
    /// </summary>
    public string Schema { get; }

    /// <summary>
    /// ID (constructor) of a TL schema.
    /// </summary>
    public uint OpCode { get; }

    /// <summary>
    /// The string ID of a schema. Uses for JSON (de)serialization.
    /// </summary>
    public string Type { get; }

    /// <param name="opCode">The opcode of a TL schema.</param>
    /// <inheritdoc cref="TLSchemaAttribute(string)"/>
    public TLSchemaAttribute(uint opCode, string schema)
    {
        schema = FilterSchema(ref schema);

        ArgumentException.ThrowIfNullOrEmpty(schema);

        Schema = schema;
        OpCode = opCode;
        Type = GetSchemaType(ref schema);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TLSchemaAttribute"/> class.
    /// </summary>
    /// <param name="schema">The string representation of a TL schema.</param>
    /// <exception cref="ArgumentNullException"/>
    public TLSchemaAttribute(string schema)
    {
        schema = FilterSchema(ref schema);

        ArgumentException.ThrowIfNullOrEmpty(schema);

        Schema = schema;
        OpCode = CalculateOpCode(ref schema);
        Type = GetSchemaType(ref schema);
    }
    public static string FilterSchema(ref string value)
    {
        value = value
            .Trim()
            .Replace(";", string.Empty)
            .Replace("(", string.Empty)
            .Replace(")", string.Empty);
        value = WhitespaceReplace().Replace(value, " ");

        return value;
    }
    public static uint CalculateOpCode(ref string value)
    {
        Span<char> chars = stackalloc char[value.Length];
        Utils.StringWriter stringWriter = new(value, chars, Encoding.ASCII);
        Span<byte> buffer = stackalloc byte[stringWriter.BytesCount];

        stringWriter.Write(buffer);

        return Crc32Algorithm.Compute(buffer);
    }
    private static string GetSchemaType(ref string value)
    {
        int index = value.IndexOf(' ');

        return index > 0 ? value[..index] : value;
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespaceReplace();
}