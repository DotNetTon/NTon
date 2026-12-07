using System.Diagnostics.CodeAnalysis;
using NTon.Adnl.Crypto;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;
using NTon.Utils;

namespace NTon.Adnl.Tests;

public class SignableTLSchemaTest
{
    private static readonly AdnlEd25519KeyPair Keys = new(
        Convert.FromHexString("2B44DBE8BCDE666F15213F02DDEA64E9D440E37DCFBB33BF1CA6881908938F89")
    );
    private readonly TestSignableTLSchema _schema = new()
    {
        Id = Keys.PublicKey,
        Data = new(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 })
    };

    [Fact]
    public void Sign()
    {
        Assert.True(_schema.Signature.IsEmpty);

        _schema.Sign(Keys);

        Assert.Equal(64, _schema.Signature.Bytes.Length);
        Assert.Equal(
     "ZwEvbtg8tT5JEI0X5+jP7AfHxaORHfXqjXy9b32mcYaFsVz98Rdu6TKPmzhCaFisBpbqI7qO3DtnFT3mit/SAQ==",
            _schema.Signature.ToString(BytesEncoding.Base64)
        );
    }

    [Fact]
    public void Verify()
    {
        Sign();

        Assert.True(_schema.VerifySign());
    }

    [Fact]
    public void WrongPublicKeyType()
    {
        TestSignableTLSchema schema = new()
        {
            Id = new PubOverlay { Name = Hash.CreateRandom() },
            Data = ByteArray.Empty
        };
        _schema.Sign(Keys);

        Assert.Equal(
            $"The property '{nameof(TestSignableTLSchema.Id)}' of a schema '{nameof(TestSignableTLSchema)}' " +
            $"has type {nameof(PubOverlay)}. " +
            $"Should be assigned by '{nameof(IPubCipherKey)}'.",
            Assert.Throws<Ed25519Exception>(() => schema.VerifySign()).Message
        );
    }

    [Fact]
    public void EmptySignature()
    {
        Assert.Equal(
            $"Schema '{nameof(TestSignableTLSchema)}' doesn't have a signature.",
            Assert.Throws<Ed25519Exception>(() => _schema.VerifySign()).Message
        );
    }

    [Fact]
    public void InvalidSignature()
    {
        TestSignableTLSchema schema = new()
        {
            Id = Keys.PublicKey,
            Data = ByteArray.Empty,
            Signature = Ed25519Signature.Empty
        };

        Assert.Equal(
            $"Schema '{nameof(TestSignableTLSchema)}' doesn't have a signature.",
            Assert.Throws<Ed25519Exception>(() => schema.VerifySign()).Message
        );
    }

    [TLSchema("testSignableTLSchema")]
    private record TestSignableTLSchema : SignableTLSchema<TestSignableTLSchema>, IDeserializableTLSchema
    {
        public required ByteArray Data { get; init; }
        public TestSignableTLSchema() { }

        [SetsRequiredMembers]
        private TestSignableTLSchema(ref TLReader reader)
        {
            Id = reader.ReadSchema<IPublicKey>();
            Data = new(ref reader);
            Signature = new(ref reader);
        }
        public override int GetPayloadSize(bool withOpCode)
        {
            return
                base.GetPayloadSize(withOpCode) +
                Id.GetPayloadSize(true) +
                Data.GetPayloadSize(false) +
                Signature.GetPayloadSize(false);
        }
        public override void Serialize(ref TLWriter writer, bool withOpCode)
        {
            base.Serialize(ref writer, withOpCode);
            writer.WriteSchema(Id, true);
            writer.WriteSchema(Data, false);
            writer.WriteSchema(Signature, false);
        }
        public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new TestSignableTLSchema(ref reader);
    }
}