using System.Text.RegularExpressions;

namespace NTon.TLB;

/// <summary>
/// Represents a metadata of a <see cref="ITLBSchema"/>.
/// </summary>
[AttributeUsage(
    AttributeTargets.Class |
    AttributeTargets.Struct |
    AttributeTargets.Enum |
    AttributeTargets.Interface,
    AllowMultiple = true,
    Inherited = false
)]
public partial class TLBSchemaAttribute : Attribute
{
    /// <summary>
    /// The string representation of a TL-B schema.
    /// </summary>
    public string Schema { get; }

    /// <summary>
    /// ID (constructor) of a TL-B schema.
    /// </summary>
    public uint OpCode { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="TLBSchemaAttribute"/> class.
    /// </summary>
    /// <param name="schema">The string representation of a TL-B schema.</param>
    /// <exception cref="ArgumentNullException"/>
    public TLBSchemaAttribute(string schema)
    {
        schema = FilterSchema(ref schema);

        ArgumentException.ThrowIfNullOrEmpty(schema);

        Schema = schema;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TLBSchemaAttribute"/> class.
    /// </summary>
    /// <param name="opCode">The opcode of a TL-B schema.</param>
    /// <param name="schema">The string representation of a TL-B schema.</param>
    public TLBSchemaAttribute(uint opCode, string schema) : this(schema) => OpCode = opCode;
    public static string FilterSchema(ref string value)
    {
        value = value.Trim().Replace(";", string.Empty);
        value = WhitespaceReplace().Replace(value, " ");

        return value;
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespaceReplace();
}