using System.Security.Cryptography;
using NTon.Adnl.Connections.Udp;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.Tests.AdnlUdp;

public class NearestNodeFinderTest
{
    private static readonly List<Hash> NodePublicKeys = [
        Hash.FromHex("B12896D2846E3C3E4C065D192CDC56B48E2C78BA200291BF40A796C15EB2CCAF"),
        Hash.FromHex("FEA023D5BFA38DD86D46059D7F4F423EEF08972B2CCF4F9814222C018173B640"),
        Hash.FromHex("575AAA79F9A80104929E7C44655AB957ECB753075619FF68A83F5F3F2B1C794F"),
        Hash.FromHex("8D788B68E433D473DACA29568015A157DC4985422A7D4F79B7E2852903C8A578"),
        Hash.FromHex("F4E986FB074730EB4C154F36D4301B1061BA5008A46D12726FAD4CC2FF575EFE"),
        Hash.FromHex("08ECE51164F2F64473C46C4F7A04E5ADDBD14FB750644EF4497A0E1C02E1471E"),
        Hash.FromHex("4F0D17EC0EE81C31B58AC8CD84908B90031594395CBE0279E0FC80045EE6C875"),
        Hash.FromHex("69E32074C76491B91F012E3E9F80441A0B6A8647F6FF35EB55658408E27F8770"),
        Hash.FromHex("64D7B5AE30A37FBA45683AE0E1F3BA3FF8F238D6AA478DA9B6463A14E080A85A"),
        Hash.FromHex("3C136C3EEC8FF97CAC7CDE8DAA671A0EB853F6070EEBECDF5DB27ED07241CC82"),
        Hash.FromHex("4F91449698C0A2D2F2DD9E4488DC9A3715B7AC5C8AA7ACB824B42158741E36E8"),
        Hash.FromHex("AD4CA486D00F77968CA6D654DEA8D91A682C16F6A74FCE17B783CCE3B9887E11")
    ];
    private static readonly SortedList<Hash, PubED25519> Nodes = [];
    static NearestNodeFinderTest()
    {
        Hash[] copy = new Hash[NodePublicKeys.Count];
        NodePublicKeys.CopyTo(copy);
        RandomNumberGenerator.Shuffle(copy.AsSpan());

        foreach (Hash publicKey in copy)
        {
            PubED25519 publicKeyObj = new() { Key = publicKey };
            Nodes.Add(publicKeyObj.GetHash(), publicKeyObj);
        }
    }

    [Theory]
    [InlineData("34393D44D3BA88AB013177D957232BF23FB70D80676A2DE4AE1468C58996285D", 0, 1, 2)]
    [InlineData("3C7BB2591CE98C5354A569BF80DC5D1789ACC19E88DDB732DF7841EFD4B14948", 0, 1, 3)]
    [InlineData("09F4C802811042BB7A67725E4ABB88310A24FAD49B6AAB24485D730D8926E7E6", 3, 4, 5)]
    [InlineData("109A20BF3D47037976B41E11264E6CCABE45142EA62545C97844C56813D4F75B", 1, 4, 5)]
    [InlineData("63E5C367FB50D1F90E2C151B65BE7B36F0B838A22AFFB1ADA00D170D6F328BBD", 6, 7, 9)]
    [InlineData("68B9DFAD18E522CE64FC55E9CB409056B4172E6425C8A23905F396B4C7A88E7C", 6, 7, 10)]
    [InlineData("7032BA15D7D73CFCAB22CCE94925D4F20D4115994846418FB46AA4ADEB147F5A", 8, 9, 11)]
    public void LessThanClientsNumber(string publicKeyHashHex, params int[] indexes)
    {
        Hash publicKeyHash = Hash.FromHex(publicKeyHashHex);
        NearestNodeFinder<PubED25519, PubED25519> nodeFinder = new(Nodes, publicKeyHash, x => x);
        List<PubED25519> clients = nodeFinder.GetList(indexes.Length);

        Assert.Equal(indexes.Length, clients.Count);

        foreach (int index in indexes)
        {
            Hash nodePublicKey = NodePublicKeys[index];

            Assert.Contains(clients, x => x.Key == nodePublicKey);
        }
    }

    [Fact]
    public void GreaterThanClientsNumber()
    {
        NearestNodeFinder<PubED25519, PubED25519> nodeFinder = new(Nodes, Hash.CreateRandom(), x => x);

        Assert.Equal(NodePublicKeys.Count, nodeFinder.GetList(NodePublicKeys.Count).Count);
        Assert.Equal(NodePublicKeys.Count, nodeFinder.GetList(NodePublicKeys.Count + 1).Count);
    }
}