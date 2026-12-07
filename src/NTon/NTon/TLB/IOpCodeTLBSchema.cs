using System.Text.Json.Serialization;

namespace NTon.TLB;

/// <summary>
/// Exposes a <see cref="ITLBSchema">TL-B schema</see> with opcode.
/// </summary>
/// <seealso href="https://docs.ton.org/develop/data-formats/tl-b-language"/>
public interface IOpCodeTLBSchema : ITLBSchema
{
    /// <summary>
    /// <para>ID (constructor) of this schema.</para>
    /// <para>It generates in <see cref="TLBSchemaAttribute"/>.</para>
    /// </summary>
    /// <seealso href="https://docs.ton.org/develop/data-formats/tl-b-language#constructors"/>
    [JsonIgnore]
    static virtual uint OpCode { get; }
}