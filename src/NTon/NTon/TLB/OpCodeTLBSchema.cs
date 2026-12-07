using System.Reflection;

namespace NTon.TLB;

/// <summary>
/// Represents a <see cref="ITLBSchema">TL-B schema</see> with opcode.
/// </summary>
/// <typeparam name="TSelf">The type that overrides this abstract record.</typeparam>
/// <seealso href="https://docs.ton.org/develop/data-formats/tl-b-language"/>
public abstract record OpCodeTLBSchema<TSelf> : TLBSchema, IOpCodeTLBSchema
    where TSelf : ITLBSchema
{
    public static TLBSchemaAttribute MetaData { get; } = typeof(TSelf).GetCustomAttribute<TLBSchemaAttribute>()
        ?? throw new Exception($"Object '{typeof(TSelf).Name}' don't have attribute '{nameof(TLBSchemaAttribute)}'.");
    public static uint OpCode { get; } = MetaData.OpCode;

    /// <inheritdoc/>
    public OpCodeTLBSchema() { }

    /// <remarks>
    /// Calling the base method initiates <see cref="AssertOpCode">reading and checking</see> the opcode for compliance with this scheme.
    /// </remarks>
    /// <inheritdoc/>
    /// <inheritdoc cref="AssertOpCode" path="/exception"/>
    public OpCodeTLBSchema(ref CellSlice slice) : base(ref slice) => AssertOpCode(ref slice);
    public override int GetPayloadSize() => 32;

    /// <remarks>
    /// Calling the base method initiates storing opcode to the <see cref="CellBuilder"/>.
    /// </remarks>
    /// <inheritdoc/>
    public override void Serialize(ref CellBuilder builder) => builder.StoreUInt32(OpCode);

    /// <summary>
    /// Verifies that specified opcode is equivalent <see cref="OpCode"/> of this schema.
    /// If opcodes are not equivalent, an exception will be thrown.
    /// </summary>
    /// <param name="slice">The cell slice.</param>
    /// <inheritdoc cref="OpCodeTLBSchemaExtensions.AssertOpCode(uint, uint, ref CellSlice)" path="/exception"/>
    protected void AssertOpCode(ref CellSlice slice)
        => OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt32(), ref slice);
}