using NTon.Base.TLB.Crypto;
using NTon.Base.TLB.Messages;

namespace NTon.Tests.TLBSchemas;

public class TLBSchemaTest
{
    [Fact]
    public void Equality()
    {
        SigPubKey schema1 = new() { PubKey = Hash.CreateRandom() };
        SigPubKey schema2 = new() { PubKey = Hash.CreateRandom() };
        SigPubKey schema1Copy = new() { PubKey = schema1.PubKey };
        SigPubKey schema1Clone = schema1 with { };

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
        MsgAddressStd address = new(Address.CreateRandom());
        IMessageInfo schema1 = new ExtOutMsgInfo { Source = address };
        IMessageInfo schema2 = new ExtOutMsgInfoRelaxed { Source = address };

        Assert.NotEqual(schema1, schema2);
        Assert.Equal(schema1.GetHashCode(), schema2.GetHashCode());
        Assert.Equal(schema1.GetHash(), schema2.GetHash()); // hash algo is same
    }

    [Fact]
    public void DontCloneHash()
    {
        SigPubKey schema = new() { PubKey = Hash.CreateRandom() };
        Hash schemaHash = schema.GetHash();
        SigPubKey schemaClone = schema with { PubKey = Hash.CreateRandom() };
        Hash schemaCloneHash = schemaClone.GetHash();

        Assert.NotEqual(schemaClone, schema);
        Assert.NotEqual(schemaCloneHash, schemaHash);
        Assert.NotEqual(schemaClone.PubKey, schema.PubKey);
    }

    [Fact]
    public void Deserialized()
    {
        SigPubKey schema = new() { PubKey = Hash.CreateRandom() };
        SigPubKey schemaCompare = schema.ToCell().Load<SigPubKey>();

        Assert.Equal(schema, schemaCompare);
    }
}