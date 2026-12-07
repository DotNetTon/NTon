using System.Formats.Asn1;
using System.Security.Cryptography;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.X509;

namespace NTon.Adnl.Connections.Quic;

internal class PfxBuilder(X509Certificate certificate, AsymmetricKeyParameter privateKey)
{
    private readonly byte[] _certificate = certificate.GetEncoded();
    private readonly byte[] _privateKey = ExportPrivateKeyToPkcs8((Ed25519PrivateKeyParameters)privateKey);
    private static byte[] ExportPrivateKeyToPkcs8(Ed25519PrivateKeyParameters privateKey)
    {
        PrivateKeyInfo privateKeyInfo = new(AdnlQuicCryptoExtension.Ed25519Identifier,
            new DerOctetString(privateKey.GetEncoded())
        );

        return privateKeyInfo.GetDerEncoded();
    }
    public byte[] Build()
    {
        byte[] authenticatedSafe = BuildAuthenticatedSafe();
        AsnWriter writer = new AsnWriter(AsnEncodingRules.DER);

        using (writer.PushSequence()) // PFX
        {
            writer.WriteInteger(3); // version

            // authSafe
            using (writer.PushSequence())
            {
                writer.WriteObjectIdentifier("1.2.840.113549.1.7.1");

                using (writer.PushSequence(new Asn1Tag(TagClass.ContextSpecific, 0)))
                    writer.WriteOctetString(authenticatedSafe);
            }
        }

        return writer.Encode();
    }
    private byte[] BuildAuthenticatedSafe()
    {
        AsnWriter writer = new AsnWriter(AsnEncodingRules.DER);

        using (writer.PushSequence())
        {
            WriteCertBag(writer);
            WriteKeyBag(writer);
        }

        return writer.Encode();
    }
    private void WriteCertBag(AsnWriter writer)
    {
        using (writer.PushSequence()) // ContentInfo
        {
            writer.WriteObjectIdentifier("1.2.840.113549.1.7.1"); // data

            using (writer.PushSequence(new Asn1Tag(TagClass.ContextSpecific, 0)))
            {
                using (writer.PushOctetString()) // SafeContents
                {
                    using (writer.PushSequence()) // SEQUENCE OF SafeBag
                    {
                        using (writer.PushSequence()) // SafeBag
                        {
                            // bagId = certBag
                            writer.WriteObjectIdentifier("1.2.840.113549.1.12.10.1.3");

                            // bagValue [0]
                            using (writer.PushSequence(new Asn1Tag(TagClass.ContextSpecific, 0)))
                            {
                                using (writer.PushSequence()) // CertBag
                                {
                                    writer.WriteObjectIdentifier("1.2.840.113549.1.9.22.1"); // x509Certificate

                                    using (writer.PushSequence(new Asn1Tag(TagClass.ContextSpecific, 0)))
                                        writer.WriteOctetString(_certificate);
                                }
                            }

                            // localKeyID
                            using (writer.PushSetOf())
                            {
                                using (writer.PushSequence())
                                {
                                    writer.WriteObjectIdentifier("1.2.840.113549.1.9.21");

                                    using (writer.PushSetOf())
                                        writer.WriteOctetString(SHA1.HashData(_certificate));
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    private void WriteKeyBag(AsnWriter writer)
    {
        using (writer.PushSequence()) // ContentInfo
        {
            writer.WriteObjectIdentifier("1.2.840.113549.1.7.1"); // data

            using (writer.PushSequence(new Asn1Tag(TagClass.ContextSpecific, 0)))
            {
                using (writer.PushOctetString()) // SafeContents
                {
                    using (writer.PushSequence()) // SEQUENCE OF SafeBag
                    {
                        using (writer.PushSequence()) // SafeBag
                        {
                            // bagId = keyBag (не зашифрованный)
                            writer.WriteObjectIdentifier("1.2.840.113549.1.12.10.1.1");

                            using (writer.PushSequence(new Asn1Tag(TagClass.ContextSpecific, 0)))
                            {
                                // PrivateKeyInfo
                                writer.WriteEncodedValue(_privateKey);
                            }

                            // localKeyID
                            using (writer.PushSetOf())
                            {
                                using (writer.PushSequence())
                                {
                                    writer.WriteObjectIdentifier("1.2.840.113549.1.9.21");

                                    using (writer.PushSetOf())
                                        writer.WriteOctetString(SHA1.HashData(_certificate));
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}