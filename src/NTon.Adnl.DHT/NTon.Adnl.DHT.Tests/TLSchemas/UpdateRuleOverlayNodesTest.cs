using System.Security.Cryptography;
using NTon.Adnl.Crypto;
using NTon.Adnl.DHT.TL;
using NTon.Adnl.Overlay.TL;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;

namespace NTon.Adnl.DHT.Tests.TLSchemas;

public class UpdateRuleOverlayNodesTest
{
    private static readonly PubOverlay OverlayId = new() { Name = Hash.CreateRandom() };
    private static readonly AdnlEd25519KeyPair NodeKeys = new();
    private static readonly OverlayNodeV1 Node;
    private static readonly OverlayNodesV1 Nodes;
    private static readonly DhtKeyDescription KeyDescription;
    private readonly DhtValue _dhtValue;
    static UpdateRuleOverlayNodesTest()
    {
        Node = new()
        {
            Id = NodeKeys.PublicKey,
            Overlay = OverlayId.GetHash(),
            Version = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds() + IOverlayNode.MaxTTL
        };
        Node.Sign(NodeKeys);
        Nodes = new([Node]);
        KeyDescription = new()
        {
            Id = OverlayId,
            Key = new()
            {
                Id = OverlayId.GetHash(),
                Name = DhtKey.NameNodes
            },
            UpdateRule = DhtUpdateRuleOverlayNodes.Instance
        };

        Assert.True(Node.VerifySign());
    }
    public UpdateRuleOverlayNodesTest()
    {
        _dhtValue = new(KeyDescription, Nodes, DhtValue.MaxTTL);
    }

    [Fact]
    public void IsValid()
    {
        DhtValue value = _dhtValue with { };

        Assert.IsType<PubOverlay>(_dhtValue.Id);
        Assert.Equal(_dhtValue.Id, _dhtValue.KeyDescription.Id);
        Assert.True(_dhtValue.KeyDescription.IsValid);
        Assert.True(_dhtValue.KeyDescription.Signature.IsEmpty);
        Assert.True(_dhtValue.Signature.IsEmpty);
        Assert.True(DhtUpdateRuleOverlayNodes.Instance.CheckValue(ref value));
    }

    [Fact]
    public void IdIsNotPubOverlay()
    {
        PubED25519 anotherOverlayId = new() { Key = OverlayId.Name };
        DhtValue value = _dhtValue with
        {
            Id = anotherOverlayId,
            KeyDescription = _dhtValue.KeyDescription with
            {
                Id = anotherOverlayId,
                Key = _dhtValue.KeyDescription.Key with
                {
                    Id = anotherOverlayId.GetHash()
                }
            }
        };

        Assert.False(DhtUpdateRuleOverlayNodes.Instance.CheckValue(ref value));
    }

    [Fact]
    public void DifferentPublicKeys()
    {
        PubOverlay anotherPublicKey = new() { Name = Hash.CreateRandom() };
        DhtValue value = _dhtValue with
        {
            KeyDescription = _dhtValue.KeyDescription with
            {
                Id = anotherPublicKey,
                Key = _dhtValue.KeyDescription.Key with
                {
                    Id = anotherPublicKey.GetHash()
                }
            }
        };

        Assert.False(DhtUpdateRuleOverlayNodes.Instance.CheckValue(ref value));
    }

    [Fact]
    public void KeyDescriptionSignatureIsNotEmpty()
    {
        DhtValue value = _dhtValue with
        {
            KeyDescription = _dhtValue.KeyDescription with
            {
                Signature = new(RandomNumberGenerator.GetBytes(Ed25519Signature.BytesSize))
            }
        };

        Assert.True(value.Signature.IsEmpty);
        Assert.False(value.KeyDescription.Signature.IsEmpty);
        Assert.False(DhtUpdateRuleOverlayNodes.Instance.CheckValue(ref value));
    }

    [Fact]
    public void ValueSignatureIsNotEmpty()
    {
        DhtValue value = _dhtValue with
        {
            Signature = new(RandomNumberGenerator.GetBytes(Ed25519Signature.BytesSize))
        };

        Assert.False(value.Signature.IsEmpty);
        Assert.True(value.KeyDescription.Signature.IsEmpty);
        Assert.False(DhtUpdateRuleOverlayNodes.Instance.CheckValue(ref value));
    }

    [Fact]
    public void EmptyNodesList()
    {
        DhtValue value = _dhtValue with
        {
            Data = OverlayNodesV1.Empty.ToBytes(true)
        };

        Assert.True(value.Signature.IsEmpty);
        Assert.True(value.KeyDescription.Signature.IsEmpty);
        Assert.False(DhtUpdateRuleOverlayNodes.Instance.CheckValue(ref value));
    }

    [Fact]
    public void WrongOverlayIdNode()
    {
        OverlayNodeV1 node = Node with { Overlay = Hash.CreateRandom() };
        node.Sign(NodeKeys);

        OverlayNodesV1 nodes = new([node]);
        DhtValue value = _dhtValue with { Data = nodes.ToBytes(true) };

        Assert.True(node.VerifySign());
        Assert.True(value.Signature.IsEmpty);
        Assert.True(value.KeyDescription.Signature.IsEmpty);
        Assert.False(DhtUpdateRuleOverlayNodes.Instance.CheckValue(ref value));
    }

    [Fact]
    public void ExpiredNode()
    {
        OverlayNodeV1 node = Node with { Version = 1 };
        node.Sign(NodeKeys);

        OverlayNodesV1 nodes = new([node]);
        DhtValue value = _dhtValue with { Data = nodes.ToBytes(true) };

        Assert.True(node.VerifySign());
        Assert.True(value.Signature.IsEmpty);
        Assert.True(value.KeyDescription.Signature.IsEmpty);
        Assert.False(DhtUpdateRuleOverlayNodes.Instance.CheckValue(ref value));
    }

    [Fact]
    public void InvalidSignatureNode()
    {
        Ed25519KeyPair anotherKeys = new();
        OverlayNodeV1 node = Node with { };
        node.Sign(anotherKeys);

        OverlayNodesV1 nodes = new([node]);
        DhtValue value = _dhtValue with { Data = nodes.ToBytes(true) };

        Assert.False(node.VerifySign());
        Assert.True(value.Signature.IsEmpty);
        Assert.True(value.KeyDescription.Signature.IsEmpty);
        Assert.False(DhtUpdateRuleOverlayNodes.Instance.CheckValue(ref value));
    }

    [Fact]
    public void UpdateNodes()
    {
        List<OverlayNodeV1> firstNodesList = new(3);
        List<OverlayNodeV1> secondNodesList = new(3);
        OverlayNodesV1 firstNodes = new(firstNodesList);
        OverlayNodesV1 secondNodes = new(secondNodesList);

        for (int i = 0; i < firstNodesList.Capacity; i++)
        {
            AdnlEd25519KeyPair firstKeyPair = new();
            AdnlEd25519KeyPair secondKeyPair = new();
            OverlayNodeV1 firstNode = new()
            {
                Id = firstKeyPair.PublicKey,
                Overlay = OverlayId.GetHash(),
                Version = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds() + i
            };
            OverlayNodeV1 secondNode = new()
            {
                Id = secondKeyPair.PublicKey,
                Overlay = OverlayId.GetHash(),
                Version = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds() + i
            };

            firstNode.Sign(firstKeyPair);
            secondNode.Sign(secondKeyPair);
            firstNodesList.Add(firstNode);
            secondNodesList.Add(secondNode);
        }

        secondNodesList.Add(firstNodesList[^1]);

        DhtValue existValue = new(KeyDescription, firstNodes, DhtValue.MaxTTL);
        DhtValue newValue = new(KeyDescription, secondNodes, DhtValue.MaxTTL);

        Assert.True(DhtUpdateRuleOverlayNodes.Instance.UpdateValue(existValue, ref newValue));

        IReadOnlyList<OverlayNodeV1> newNodes = newValue.GetDataAsSchema<OverlayNodesV1>().List;
        Assert.Equal(OverlayNodesV1.MaxNodesCount, newNodes.Count);
        Assert.Contains(secondNodesList[0], newNodes);
        Assert.Contains(secondNodesList[1], newNodes);
        Assert.Contains(secondNodesList[2], newNodes);
        Assert.Contains(firstNodesList[1], newNodes);
        Assert.Contains(firstNodesList[2], newNodes);
        Assert.DoesNotContain(firstNodesList[0], newNodes);
    }

    [Fact]
    public void UpdateNodesSkip()
    {
        List<OverlayNodeV1> nodesList = new(5);
        OverlayNodesV1 nodes = new(nodesList);

        for (int i = 0; i < nodesList.Capacity; i++)
        {
            AdnlEd25519KeyPair keys = new();
            OverlayNodeV1 node = new()
            {
                Id = keys.PublicKey,
                Overlay = OverlayId.GetHash(),
                Version = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds() + i
            };

            node.Sign(keys);
            nodesList.Add(node);
        }

        DhtValue existValue = new(KeyDescription, nodes, DhtValue.MaxTTL);
        DhtValue newValue = new(KeyDescription, nodes, DhtValue.MaxTTL);

        Assert.False(DhtUpdateRuleOverlayNodes.Instance.UpdateValue(existValue, ref newValue));
    }
}