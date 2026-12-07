using NTon.Utils;

namespace NTon.TLB;

public static class OpCodeTLBSchemaExtensions
{
    /// <summary>
    /// Verifies that two opcodes are equivalent.
    /// If opcodes are not equivalent, an exception will be thrown.
    /// </summary>
    /// <param name="expected">The expected value.</param>
    /// <param name="actual">The value to be compared against.</param>
    /// <param name="slice">The cell slice.</param>
    /// <exception cref="CellSliceException"/>
    public static void AssertOpCode(uint expected, uint actual, ref CellSlice slice)
    {
        if (expected != actual)
            throw GetException(expected.ToHex(), actual.ToHex(), ref slice);
    }

    /// <inheritdoc cref="AssertOpCode(uint, uint, ref CellSlice)"/>
    public static void AssertOpCode(byte expected, byte actual, ref CellSlice slice)
    {
        if (expected != actual)
            throw GetException(expected.ToHex(), actual.ToHex(), ref slice);
    }
    public static CellSliceException OpCodeInvalidException(uint[] expected, in uint actual, ref CellSlice slice)
        => GetException(expected.Select(x => x.ToHex()), actual.ToHex(), ref slice);
    public static CellSliceException OpCodeInvalidException(byte[] expected, in byte actual, ref CellSlice slice)
        => GetException(expected.Select(x => x.ToHex()), actual.ToHex(), ref slice);
    private static CellSliceException GetException(in string expected, in string actual, ref CellSlice slice)
        => new($"Invalid prefix: 0x{expected} expected, actual 0x{actual}.", ref slice);
    private static CellSliceException GetException(IEnumerable<string> expected, in string actual, ref CellSlice slice)
        => new($"Invalid prefix: 0x[{string.Join(",", expected)}] expected, actual 0x{actual}.", ref slice);
}