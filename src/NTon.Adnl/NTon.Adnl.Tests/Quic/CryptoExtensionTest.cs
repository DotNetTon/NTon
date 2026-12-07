using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using NTon.Adnl.Connections.Quic;
using NTon.Base.TL.Keys;
using NativePublicKey = System.Security.Cryptography.X509Certificates.PublicKey;

namespace NTon.Adnl.Tests.Quic;

public class CryptoExtensionTest
{
    private const string Spki = "MCowBQYDK2VwAyEAIHcj1Ar2FhXvJ/HRetTHVGuG47qxkpERiUmL+7JTFSo=";
    private const string PublicKey = "IHcj1Ar2FhXvJ/HRetTHVGuG47qxkpERiUmL+7JTFSo=";
    private static readonly PubED25519 TonPublicKey = new() { Key = Hash.FromBase64(PublicKey) };

    [Fact]
    public void ToNativePublicKey()
    {
        PublicKey publicKey = TonPublicKey.ToNativePublicKey();

        Assert.Equal(Spki, Convert.ToBase64String(publicKey.ExportSubjectPublicKeyInfo()));
        Assert.Equal(PublicKey, Convert.ToBase64String(publicKey.EncodedKeyValue.RawData));
    }

    [Fact]
    public void ToTonPublicKey()
    {
        byte[] spkiBytes = Convert.FromBase64String(Spki);
        NativePublicKey publicKey = NativePublicKey.CreateFromSubjectPublicKeyInfo(spkiBytes, out _);

        Assert.Equal(TonPublicKey, publicKey.ToTonPublicKey());
    }

    [Fact]
    public void NativePublicKeyEquality()
    {
        PublicKey publicKey1 = TonPublicKey.ToNativePublicKey();
        PublicKey publicKey2 = TonPublicKey.ToNativePublicKey();
        PublicKey publicKey3 = new PubED25519 { Key = Hash.CreateRandom() }.ToNativePublicKey();
        PublicKey publicKey4 = new(
            new Oid("1.3.101.113"),
            null,
            new AsnEncodedData(TonPublicKey.Key.AsSpan())
        );

        Assert.False(publicKey1.EqualsTo(null));
        Assert.True(publicKey1.EqualsTo(publicKey1));
        Assert.True(publicKey1.EqualsTo(publicKey2));
        Assert.False(publicKey1.EqualsTo(publicKey3));
        Assert.False(publicKey1.EqualsTo(publicKey4));
    }
}