using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Crypto.Ed25519;
using NTon.TLB.Cells;
using NTon.Wallets.V4.TLB;

namespace NTon.Wallets.Tests.V4Wallet;

public class WalletV4SchemasTest : BaseWalletTest
{
    [Fact]
    public void SimpleTransferBodyTest()
    {
        Hash[] hashes =
        [
            Hash.FromHex("0ACD44D3FB9545DA2FE02B649D1430D1E1E3F84E61C59040AA049301E67FF421"),
            Hash.FromHex("738DD8D6DF995CF4863FB742DD522B7A0222239EADCCE974F2ED6520B9550C89"),
            Hash.FromHex("7DC76BF80DE232E94E54AE52CA32F8904CCA9678F4D32629F906999341A3CC71"),
            Hash.FromHex("0E340FF1B2D80F0F5FC3EBFE3DA29ABB2E92FAF198C4C0A7BDE8D28C2DA1793F"),
            Hash.FromHex("0BE976376E9660389B486EB629E51FAE6B9232228B818FF92F5915C8DD876E3D")
        ];
        Ed25519Signature[] signatures =
        [
            Ed25519Signature.FromBase64("0F3TPOHGRxoKZyfpvtCXHJObu0avFHbqFBHWM+nYko3dZpTJBGqAEJomrvZMxzO0wAD6KhPpV4ZOLlg/SgMtDQ=="),
            Ed25519Signature.FromBase64("Y/tnXTnhHQDjIVWKHFyidUQEW+rxrz9HBxpFvmiv8IRXtRFZ1v5veQl7fiqLwrJQpwl7huxbb1guP5DZDTceCQ=="),
            Ed25519Signature.FromBase64("ufnRwLaLENN8Ipm+fUJDvApk1AL8iIdfb9oTkGDbwglMcYEmHJzDZhxzxXA7RWLJrK4hsg521uQs8YBXluLuAQ=="),
            Ed25519Signature.FromBase64("3EusstnpZukWLLVyDn7Vtrv+xO+n4Ta1A4YRqcSRiW02zSjPPTtnG7T/8YuGwGaLk0x9dlzwrCV2f1eIEuOEBg=="),
            Ed25519Signature.FromBase64("jJuoXrFk0CRzBwo2igR9jdFvBrQV9YRVgjHAc2Xf1ap7Igc25dyVaN8cKc19wXbVedYmfP6QMq+LwCT0HGwdBw=="),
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
                Data = new MsgInner
                {
                    SeqNo = 10,
                    ValidUntil = 123,
                    WalletId = 99,
                    Operation = new SimpleTransfer { Transfers = transfers }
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
    public void DeployAndInstallPluginBodyTest()
    {
        Hash hash = Hash.FromHex("4A2F9BB4DB426734CDE2CC42B189343374A5F81888A25E529A183370818EE167");
        Ed25519Signature signature = Ed25519Signature.FromBase64("WP8IQZylSEwMRdSqndHE3dbdQCfvk/Alc18qZkiSMygb9SWN2wyV+BdNo0n0srZ60VziQiQu3U8PYvFO3OoSCg==");
        ExternalInMsgBody body = new ExternalInMsgBody
        {
            Data = new MsgInner
            {
                SeqNo = 10,
                ValidUntil = 123,
                WalletId = 99,
                Operation = new DeployAndInstallPlugin
                {
                    Workchain = 0,
                    Balance = Grams.One,
                    StateInit = new(),
                    Body = Any.Empty
                }
            }
        }.Sign(KeyPair);

        Cell cell = body.ToCell();
        ExternalInMsgBody compareBody = cell.Load<ExternalInMsgBody>();

        Assert.Equal(signature, body.Signature);
        Assert.Equal(hash, cell.GetHash());
        Assert.Equal(body, compareBody);
        AssertResolving<ExternalInMsgBody>(cell);
    }

    [Fact]
    public void InstallPluginBodyTest()
    {
        Hash hash = Hash.FromHex("C8FF0AF2042CC60ACB042972BF1186ED6A86DC5EDCD9F5052F93E8ABBB21382D");
        Ed25519Signature signature = Ed25519Signature.FromBase64("icD0dpaiYJxENICSo7/dbTLyN+512wrbl+s3WxzRd0qJi/FCdZ5/BgsMCudSNBznHy9lTAu7r4kWDwQNqPBnBg==");
        ExternalInMsgBody body = new ExternalInMsgBody
        {
            Data = new MsgInner
            {
                SeqNo = 10,
                ValidUntil = 123,
                WalletId = 99,
                Operation = new InstallPlugin
                {
                    Address = new(Destination),
                    Amount = Grams.One,
                    QueryId = 1
                }
            }
        }.Sign(KeyPair);

        Cell cell = body.ToCell();
        ExternalInMsgBody compareBody = cell.Load<ExternalInMsgBody>();

        Assert.Equal(signature, body.Signature);
        Assert.Equal(hash, cell.GetHash());
        Assert.Equal(body, compareBody);
        AssertResolving<ExternalInMsgBody>(cell);
    }

    [Fact]
    public void RemovePluginBodyTest()
    {
        Hash hash = Hash.FromHex("05D625F46ED2A9A968B9DE33B4AA8236165945F9032F0109FF559D73A62CFE4F");
        Ed25519Signature signature = Ed25519Signature.FromBase64("Vec3RFhRPe2LMAOjNfKaBglQjvp60r9ahrAgnl8vpv/NL4ieywe7eVG06PQ+ytUBLEVhxxI2KHUZsVSn3a22Ag==");
        ExternalInMsgBody body = new ExternalInMsgBody
        {
            Data = new MsgInner
            {
                SeqNo = 10,
                ValidUntil = 123,
                WalletId = 99,
                Operation = new RemovePlugin
                {
                    Address = new(Destination),
                    Amount = Grams.One,
                    QueryId = 1
                }
            }
        }.Sign(KeyPair);

        Cell cell = body.ToCell();
        ExternalInMsgBody compareBody = cell.Load<ExternalInMsgBody>();

        Assert.Equal(signature, body.Signature);
        Assert.Equal(hash, cell.GetHash());
        Assert.Equal(body, compareBody);
        AssertResolving<ExternalInMsgBody>(cell);
    }

    [Fact]
    public void StorageTest()
    {
        WalletStorage storage = new()
        {
            SeqNo = 111,
            PublicKey = new(KeyPair.PublicKey),
            WalletId = 222
        };

        Cell cell = storage.ToCell();
        Hash hash = Hash.FromHex("507696DA6EC5EEF424F56B23D520876D95DDBF2085C8522A20DA53004B64905A");
        WalletStorage compareStorage = cell.Load<WalletStorage>();

        Assert.Equal(hash, cell.GetHash());
        Assert.Equal(storage.SeqNo, compareStorage.SeqNo);
        Assert.Equal(storage.PublicKey, compareStorage.PublicKey);
        Assert.Equal(storage.WalletId, compareStorage.WalletId);
        Assert.Empty(storage.Plugins);
    }
}