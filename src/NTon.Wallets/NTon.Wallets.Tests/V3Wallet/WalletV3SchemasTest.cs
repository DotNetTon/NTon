using NTon.Base.TLB.Messages;
using NTon.Crypto.Ed25519;
using NTon.TLB.Cells;
using NTon.Wallets.V3.TLB;

namespace NTon.Wallets.Tests.V3Wallet;

public class WalletV3SchemasTest : BaseWalletTest
{
    [Fact]
    public void BodyTest()
    {
        Hash[] hashes =
        [
            Hash.FromHex("53365BFE53B0B07E291B987A493AC835610F9E8ACED4222477FEC50E2F449C2D"),
            Hash.FromHex("2A5A9739FF807999118139F35ADB6B005C12EED724B323B84A3D2AB270C0AD3F"),
            Hash.FromHex("A6C47F438105C44CED02F587BEC3F9CEBE72E672E99B45AC12CED5E290E713D6"),
            Hash.FromHex("D2BF57DA826BB4E9922D2285D291F7B42EF210E5F0241DB2A986F32B3AC6B321"),
            Hash.FromHex("3C9DB9101FFBD4B53ABCC3A1956865771EA01E2A1C944754DE7940538B499FBB")
        ];
        Ed25519Signature[] signatures =
        [
            Ed25519Signature.FromBase64("G719dPGZY2U4b4dS7JR2e0eFGLaOHzYCSl42CepO9n5cOoDoKVcwce3VdjQ0934AD8bagzykN01bvb3yxp0gDA=="),
            Ed25519Signature.FromBase64("RaXrNaKKOLPU+m9ae5u96w79YAxNCti5Uenn9kIxJzT2sYT6lVwtgRxcRjDMsHuW9kceH2mne1uU3WrzEBs1DA=="),
            Ed25519Signature.FromBase64("r+QvYWrmky7SlgV0baD/qQEX0UZK9vgd+NxZIn58XNLt0qHwfsPyL8jAW7nB8h9X2pyypRAeAgoUPUgKbd2RBA=="),
            Ed25519Signature.FromBase64("RSgTSnrZYD0KAUzDytainsEWZfurXVAo8dtcBBvRDBUMtpRA3U5uK/o1smps1+SHyNDuNTrdZohgHDjNHTiqAA=="),
            Ed25519Signature.FromBase64("DZkNM7TRgJ97/LzLbs4reAJaKOmaxoqeiFhK0YxSeE94P6b1XUm0sLuTG6R7lSOOZWrQqbdbjrlbrUXOXDwqCg=="),
        ];

        for (int i = 0; i < hashes.Length; i++)
        {
            SimpleTransfer.Transfer[] transfers = new SimpleTransfer.Transfer[i];

            for (int q = 0; q < transfers.Length; q++)
            {
                transfers[q] = new()
                {
                    Mode = MessageMode.BounceTransaction,
                    Data = new WalletTransfer(Destination).CreateMessage()
                };
            }

            ExternalInMsgBody body = new ExternalInMsgBody
            {
                Data = new SimpleTransfer
                {
                    SeqNo = 10,
                    ValidUntil = 123,
                    WalletId = 99,
                    Transfers = transfers
                }
            }.Sign(KeyPair);
            Cell cell = body.ToCell();
            ExternalInMsgBody compareBody = cell.Load<ExternalInMsgBody>();

            Assert.Equal(signatures[i], body.Signature);
            Assert.Equal(hashes[i], cell.GetHash());
            Assert.Equal(body, compareBody);
            AssertResolving<ExternalInMsgBody>(cell);
        }
    }

    [Fact]
    public void StorageTest()
    {
        Hash hash = Hash.FromHex("FF576D02574BA373FC6FF935760DF25B1EC17E9961FCF9D16F560952A0F7D1C8");
        WalletStorage storage = new()
        {
            SeqNo = 111,
            PublicKey = new(KeyPair.PublicKey),
            WalletId = 222
        };
        Cell cell = storage.ToCell();

        Assert.Equal(hash, cell.GetHash());
        Assert.Equal(storage, cell.Load<WalletStorage>());
    }
}