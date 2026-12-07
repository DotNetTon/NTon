using NTon.Utils;

namespace NTon.TL;

public static class TLSchemaExtensions
{
    /// <param name="schema">The TL schema to serialize.</param>
    extension(ITLSchema schema)
    {
        /// <inheritdoc cref="ITLSchema.ToBytes(bool)"/>
        public byte[] ToBytes(bool withOpCode)
        {
            int payloadSize = schema.GetPayloadSize(withOpCode);
            byte[] data = new byte[payloadSize];
            schema.ToBytes(data, withOpCode);

            return data;
        }

        /// <inheritdoc cref="ITLSchema.ToBytes(bool)"/>
        public int ToBytes(Span<byte> destination, bool withOpCode)
        {
            TLWriter writer = new(destination);

            writer.WriteSchema(schema, withOpCode);
            writer.EndWrite();

            return writer.Position;
        }
    }
    public static TLReaderException OpCodeInvalidException(uint expected, in uint actual, ref TLReader reader)
        => GetException(expected.ToHex(), actual.ToHex(), ref reader);
    public static TLReaderException OpCodeInvalidException(uint[] expected, in uint actual, ref TLReader reader)
        => GetException(expected.Select(x => x.ToHex()), actual.ToHex(), ref reader);
    private static TLReaderException GetException(in string expected, in string actual, ref TLReader reader)
        => new($"Invalid prefix: 0x{expected} expected, actual 0x{actual}.", ref reader);
    private static TLReaderException GetException(IEnumerable<string> expected, in string actual, ref TLReader reader)
        => new($"Invalid prefix: 0x[{string.Join(",", expected)}] expected, actual 0x{actual}.", ref reader);
}