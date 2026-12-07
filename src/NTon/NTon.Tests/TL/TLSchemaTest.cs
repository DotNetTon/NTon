using NTon.Base.TL.Keys;
using NTon.TL;

namespace NTon.Tests.TL;

public class TLSchemaTest
{
    [Fact]
    public void Equality()
    {
        PubED25519 schema1 = new() { Key = Hash.CreateRandom() };
        PubED25519 schema2 = new() { Key = Hash.CreateRandom() };
        PubED25519 schema1Copy = new() { Key = schema1.Key };
        PubED25519 schema1Clone = schema1 with { };

        void AssertEquals()
        {
            Assert.NotEqual(schema1, schema2);
            Assert.NotEqual(schema1.GetHashCode(), schema2.GetHashCode());
            Assert.Equal(schema1, schema1Copy);
            Assert.Equal(schema1.GetHashCode(), schema1Copy.GetHashCode());
            Assert.Equal(schema1, schema1Clone);
            Assert.Equal(schema1.GetHashCode(), schema1Clone.GetHashCode());
        }

        AssertEquals();

        schema1.GetHash();
        AssertEquals();

        schema2.GetHash();
        AssertEquals();

        schema1Copy.GetHash();
        AssertEquals();

        schema1Clone.GetHash();
        AssertEquals();
    }

    [Fact]
    public void DifferentType()
    {
        IPubCipherKey schema1 = new PubED25519 { Key = Hash.CreateRandom() };
        IPubCipherKey schema2 = new PubAES { Key = schema1.Key };

        Assert.NotEqual(schema1, schema2);
        Assert.NotEqual(schema1.GetHashCode(), schema2.GetHashCode());
        Assert.NotEqual(schema1.GetHash(), schema2.GetHash());
        Assert.Equal(schema1.Key, schema2.Key);
    }

    [Fact]
    public void DontCloneHash()
    {
        PubED25519 schema = new() { Key = Hash.CreateRandom() };
        Hash schemaHash = schema.GetHash();
        PubED25519 schemaClone = schema with { Key = Hash.CreateRandom() };
        Hash schemaCloneHash = schemaClone.GetHash();

        Assert.NotEqual(schemaClone, schema);
        Assert.NotEqual(schemaCloneHash, schemaHash);
        Assert.NotEqual(schemaClone.Key, schema.Key);
    }

    [Fact]
    public void Deserialized()
    {
        PubED25519 schema = new() { Key = Hash.CreateRandom() };
        PubED25519 schemaCompare = TLSchemaMap.DeserializeSchema<PubED25519>(schema.ToBytes(true));

        Assert.Equal(schema, schemaCompare);
    }
}