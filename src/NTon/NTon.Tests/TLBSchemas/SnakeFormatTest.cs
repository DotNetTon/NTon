using NTon.Base.TLB;
using NTon.Base.TLB.TokenData;
using NTon.TLB.Cells.Bag;

namespace NTon.Tests.TLBSchemas;

public class SnakeFormatTest
{
    [Fact]
    public void OnChain()
    {
        Dictionary<Hash, string> values = new()
        {
            { Hash.FromBase64("gqNTf/Dbzn7sNdae3DoYnubxfYLzU6VT+aqWywvjzok="), "ARBUZ" },
            { Hash.FromBase64("t2p8oVPCRnFlgzW70IlGNQ/8Yh+hxRbnEjCV1P/VxYE="), "ARBUZ" },
            { Hash.FromBase64("7oD9Lx4DSA4igjY1lu51LXuyf1B3a5UIagJ5GJZ1kj4="), "9" },
            { Hash.FromBase64("YQXWzHavQAMl6U1YjOURvlv9u3O0N9xR7KQ5F9ekPj0="), "https://i.postimg.cc/XJgVf7pb/arb.png" },
            { Hash.FromBase64("yQRvejetDqfO5zNVmE+lQomC+LN8j3vOyR96xxp80QQ="), "Watermelon Festival inter-blockchain token " }
        };
        BoC boc = BoC.FromHex("B5EE9C7201020E0100013000010300C00102012002030143BFF082EB663B57A00192F4A6AC467288DF2DFEDDB9DA1BEE28F6521C8BEBD21F1EC0040201200506004C0068747470733A2F2F692E706F7374696D672E63632F584A6756663770622F6172622E706E6702012007080201200A0B0141BF4546A6FFE1B79CFDD86BAD3DB874313DCDE2FB05E6A74AA7F3552D9617C79D13090141BF6ED4F942A7848CE2CB066B77A1128C6A1FF8C43F438A2DCE24612BA9FFAB8B0309000C00415242555A0141BF5208DEF46F5A1D4F9DCE66AB309F4A851305F166F91EF79D923EF58E34F9A2090C0141BF5D01FA5E3C06901C45046C6B2DDCEA5AF764FEA0EED72A10D404F2312CEB247D0D00580057617465726D656C6F6E20466573746976616C20696E7465722D626C6F636B636861696E20746F6B656E2000040039");
        IFullContent content = boc.RootCells[0].Load<IFullContent>();

        OnChain onChain = Assert.IsType<OnChain>(content);
        Assert.Equal(values.Count, onChain.Data.Count);

        foreach (KeyValuePair<Hash, string> row in values)
        {
            Assert.True(onChain.Data.TryGetValue(row.Key, out Ref<IContentData> data));
            SnakeContent snakeContent = Assert.IsType<SnakeContent>(data.Value);
            Assert.Equal(row.Value, snakeContent.Text);
        }
    }

    [Fact]
    public void OffChain()
    {
        BoC boc = BoC.FromHex("B5EE9C7201010101002A0000500168747470733A2F2F7374617469632E73746F6E2E66692F6A6574746F6E2F73746F6E2E6A736F6E");
        IFullContent content = boc.RootCells[0].Load<IFullContent>();

        OffChain offChain = Assert.IsType<OffChain>(content);
        Assert.Equal("https://static.ston.fi/jetton/ston.json", offChain.Uri);
        Assert.Equal(boc.RootCells[0], offChain.ToCell());
    }
}