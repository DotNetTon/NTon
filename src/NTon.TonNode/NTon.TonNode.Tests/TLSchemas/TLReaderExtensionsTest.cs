using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonNode.Tests.TLSchemas;

public class TLReaderExtensionsTest
{
    [Fact]
    public void ReadSchemasUnique()
    {
        Hash[] hashes = [
            Hash.CreateRandom(),
            Hash.CreateRandom()
        ];
        Span<byte> buffer = stackalloc byte[4 + Hash.BytesSize * hashes.Length];
        TLWriter writer = new(buffer);
        TLReader reader = new(buffer);

        writer.WriteSchemas(hashes, false);
        Hash[] actual = reader.ReadSchemasUnique<Hash, Hash>(x => x);

        Assert.Equal(hashes, actual);
    }

    [Fact]
    public void ReadSchemasDiplicate()
    {
        Hash duplicate = Hash.CreateRandom();
        Hash[] hashes = [
            Hash.CreateRandom(),
            duplicate,
            Hash.CreateRandom(),
            duplicate
        ];

        TLReaderException ex = Assert.Throws<TLReaderException>(() =>
        {
            Span<byte> buffer = stackalloc byte[4 + Hash.BytesSize * hashes.Length];
            TLWriter writer = new(buffer);
            TLReader reader = new(buffer);

            writer.WriteSchemas(hashes, false);
            reader.ReadSchemasUnique<Hash, Hash>(x => x);
        });
        Assert.Equal($"Found duplicate '{duplicate}' in unique list.", ex.Message);
    }
}