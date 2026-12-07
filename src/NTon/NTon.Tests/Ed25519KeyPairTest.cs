using System.Buffers.Binary;
using System.Security.Cryptography;
using NTon.Crypto.Ed25519;

namespace NTon.Tests;

public class Ed25519KeyPairTest
{
    private const string PublicKey = "6AFA456C0D54E8962DA0C4C35EF3145344F63A87F5E2A8DAE0248ECF75720284";
    private const string PrivateKey = "B38078AAB7EF586076B54FCC3215BE0CFE57B228D0A7219CA7F43CAA94702004";

    [Fact]
    public void InitRandom()
    {
        Ed25519KeyPair keys1 = new();
        Ed25519KeyPair keys2 = new();

        Assert.False(keys1.PublicKey.Span.SequenceEqual(keys2.PublicKey.Span));
    }

    [Fact]
    public void InitFromBytes()
    {
        Ed25519KeyPair keys = new(Convert.FromHexString(PrivateKey));

        Assert.Equal(PublicKey, Convert.ToHexString(keys.PublicKey.Span));
    }

    [Fact]
    public void Signing()
    {
        Ed25519KeyPair keys = new();
        byte[] data = RandomNumberGenerator.GetBytes(32);
        Ed25519Signature signature = keys.Sign(data);

        Assert.True(keys.VerifySign(data, signature));
    }

    [Theory]
    [InlineData(
        "B38078AAB7EF586076B54FCC3215BE0CFE57B228D0A7219CA7F43CAA94702004",
        "8DB6EB037F2140AD8B3E05489A381B87DFA42C739DDC7B86A1FD4A91F62196D6",
        "E6E26E3A8668F7E3BB4C891B37C9B1CE465021A70A67E0C40E2C51174F11FC3D"
    )]
    [InlineData(
        "AA107F78585811EC74894450887BAC803F871F4D0150376B57431A3F35EA0756",
        "EB9E7C9EA43D49AF245612F296FAE3057833FF72459D7B04598890BEF87866E6",
        "6386ADC3D2F44BCF14AB863168FCBFABC40982BE8D65FB521EF1F455480B5210"
    )]
    public void CalculateSharedSecret(string privateKey, string otherPublicKey, string sharedKey)
    {
        Ed25519KeyPair keys = new(Convert.FromHexString(privateKey));
        byte[] sharedKeyBytes = keys.CalculateAgreement(Convert.FromHexString(otherPublicKey));

        Assert.Equal(sharedKey, Convert.ToHexString(sharedKeyBytes));
    }

    [Fact]
    public void SharedSecretBetweenKeyPairs()
    {
        Ed25519KeyPair keys1 = new();
        Ed25519KeyPair keys2 = new();

        byte[] sharedKey1 = keys1.CalculateAgreement(keys2.PublicKey.Span);
        byte[] sharedKey2 = keys2.CalculateAgreement(keys1.PublicKey.Span);

        Assert.True(sharedKey1.SequenceEqual(sharedKey2));
    }

    [Theory]
    [InlineData(1234567890, "A7DC241C4EAE5F7DE3C94591FC14A9AB3AAAA7A140EE31F330A9ACABA1ECD1A0")]
    [InlineData(9876543210, "F09D97FDE2D909C657619A7F0D42BC9C39AE1F5A647CFC4B7B0FD7725A715722")]
    public void DerivePrivateKey(long deriveInfo, string newPrivateKey)
    {
        Ed25519KeyPair keys = new(Convert.FromHexString(PrivateKey));
        Span<byte> buffer = stackalloc byte[8];

        BinaryPrimitives.WriteInt64LittleEndian(buffer, deriveInfo);
        byte[] derivedKey = keys.DerivePrivateKey(buffer);

        Assert.Equal(newPrivateKey, Convert.ToHexString(derivedKey));
    }
}