using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using NTon.Adnl.Crypto;
using NTon.Base.TL.Keys;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Operators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.X509;
using Org.BouncyCastle.X509.Extension;

namespace NTon.Adnl.Connections.Quic;

public static class AdnlQuicCryptoExtension
{
    private const string Ed25519Oid = "1.3.101.112";
    public static AlgorithmIdentifier Ed25519Identifier { get; } = new(new DerObjectIdentifier(Ed25519Oid));
    private static readonly Oid Ed25519NativeOid = new(Ed25519Oid);
    public static byte[] CreatePkcs12(this AdnlEd25519KeyPair keys, string commonName)
    {
        AsymmetricCipherKeyPair keyPair = new AsymmetricCipherKeyPair(
            new Ed25519PublicKeyParameters(keys.PublicKey.AsSpan()),
            new Ed25519PrivateKeyParameters(keys.PrivateKey.AsSpan())
        );
        X509V3CertificateGenerator certGen = new();
        X509Name dn = new($"CN={commonName}");
        DateTime now = DateTime.UtcNow;

        certGen.SetIssuerDN(dn);
        certGen.SetSubjectDN(dn);
        certGen.SetSerialNumber(BigInteger.One);
        certGen.SetNotBefore(now);
        certGen.SetNotAfter(now.AddYears(20));
        certGen.SetPublicKey(keyPair.Public);
        certGen.AddExtension(
            X509Extensions.SubjectKeyIdentifier,
            false,
            X509ExtensionUtilities.CreateSubjectKeyIdentifier(keyPair.Public)
        );
        certGen.AddExtension(
            X509Extensions.AuthorityKeyIdentifier,
            false,
            X509ExtensionUtilities.CreateAuthorityKeyIdentifier(keyPair.Public)
        );
        certGen.AddExtension(X509Extensions.BasicConstraints, true, new BasicConstraints(true));

        Asn1SignatureFactory signatureFactory = new(Ed25519Identifier, keyPair.Private);
        Org.BouncyCastle.X509.X509Certificate certificate = certGen.Generate(signatureFactory);
        PfxBuilder pfxBuilder = new(certificate, keyPair.Private);

        return pfxBuilder.Build();
    }
    public static PublicKey ToNativePublicKey(this IPubCipherKey tonPublicKey)
    {
        Oid oid = tonPublicKey switch
        {
            PubED25519 => Ed25519NativeOid,
            _ => throw new NotSupportedException(tonPublicKey.GetType().Name)
        };
        AsnEncodedData asnEncodedData = new(tonPublicKey.Key.AsSpan());

        return new(oid, null, asnEncodedData);
    }
    public static IPubCipherKey ToTonPublicKey(this PublicKey nativePublicKey)
    {
        return nativePublicKey.Oid.Value switch
        {
            Ed25519Oid => new PubED25519 { Key = new Hash(nativePublicKey.EncodedKeyValue.RawData) },
            _ => throw new NotSupportedException(nativePublicKey.Oid.Value)
        };
    }
    public static bool EqualsTo(this PublicKey publicKey, PublicKey? other)
    {
        ArgumentNullException.ThrowIfNull(publicKey);

        if (other is null)
            return false;

        if (ReferenceEquals(publicKey, other))
            return true;

        return
            publicKey.Oid.Value == other.Oid.Value &&
            publicKey.EncodedKeyValue.RawData.SequenceEqual(other.EncodedKeyValue.RawData);
    }
}