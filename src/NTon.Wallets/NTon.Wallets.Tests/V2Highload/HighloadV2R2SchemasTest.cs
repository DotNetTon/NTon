using NTon.Base.TLB.Messages;
using NTon.Crypto.Ed25519;
using NTon.TLB.Cells;
using NTon.Wallets.HighloadV2.TLB;

namespace NTon.Wallets.Tests.V2Highload;

public class HighloadV2R2SchemasTest : BaseWalletTest
{
    [Fact]
    public void BodyTest()
    {
        Hash hash = Hash.FromHex("FEA1D4CBC6E27E1E79916F7FF6BECB7F41E9DF54D79482FC0C87E8ECA18636D1");
        Ed25519Signature signature = Ed25519Signature.FromBase64("vZAzbFGDMUStXC0xcvuzYADQeqAYBVUz3ehOoqP6zaoNHSkrb9E1fsuS8Uy5ciPJVkbzuJcmsL2b0simKvBtDw==");
        ExternalInMsgBody body = new ExternalInMsgBody
        {
            MsgInner = new()
            {
                SubWalletId = 99,
                QueryId = 55,
                Queries = new()
                {
                    {
                        0,
                        new()
                        {
                            Mode = MessageMode.BounceTransaction,
                            Message = new WalletTransfer(Destination).CreateMessage()
                        }
                    }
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
}