using NTon.Base.TLB.Messages;
using NTon.Crypto.Ed25519;
using NTon.TLB.Cells;
using NTon.Wallets.HighloadV3.TLB;

namespace NTon.Wallets.Tests.V3Highload;

public class HighloadV3R1SchemasTest : BaseWalletTest
{
    [Fact]
    public void BodyTest()
    {
        Hash hash = Hash.FromHex("EC8AB2A49272C1A711F193EAE53A92FF512AD6E2DD5E00C6B9235DF6C67F9AAF");
        Ed25519Signature signature = Ed25519Signature.FromBase64("zbbVt+GzLytZGja5Fqa/MJEvAqzslsuUyIpUEFWijzq+FJ5++SpXgcuis5CqevgM3yCfdWt3DBCNUFCAA5VgCw==");
        ExternalInMsgBody body = new ExternalInMsgBody
        {
            MsgInner = new()
            {
                SubWalletId = 99,
                Message = new WalletTransfer(Destination).CreateMessage(),
                Mode = MessageMode.BounceTransaction,
                QueryId = new()
                {
                    Shift = 55,
                    BitNumber = 527
                },
                CreatedAt = 123,
                Timeout = 10
            }
        }.Sign(KeyPair);

        Cell cell = body.ToCell();
        ExternalInMsgBody compareBody = cell.Load<ExternalInMsgBody>();

        Assert.Equal(signature, body.Signature);
        Assert.Equal(hash, cell.GetHash());
        Assert.Equal(body, compareBody);
        AssertResolving<ExternalInMsgBody>(cell);
    }
}