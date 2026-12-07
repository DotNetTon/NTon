using System.Security.Cryptography;
using NTon.Adnl.Overlay.TL;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.Overlay.Tests.TLSchemas;

public class OverlayNodesTest
{
    private readonly OverlayNodesList<OverlayNodeV1> _list = new(5);
    public OverlayNodesTest()
    {
        Assert.Empty(_list);
        Assert.Equal(5, _list.Capacity);
    }

    [Fact]
    public void DuplicateId()
    {
        OverlayNodeV1 node = new()
        {
            Id = new PubED25519 { Key = Hash.CreateRandom() },
            Overlay = Hash.CreateRandom(),
            Version = 1
        };
        OverlayNodeV1 nodeCopy = node with { };

        _list.Add(node);
        Assert.Single(_list);

        // add same object
        _list.Add(node);
        Assert.Single(_list);

        // add copy
        _list.Add(nodeCopy);
        Assert.Single(_list);
    }

    [Fact]
    public void UpdateVersion()
    {
        OverlayNodeV1 node = new()
        {
            Id = new PubED25519 { Key = Hash.CreateRandom() },
            Overlay = Hash.CreateRandom(),
            Version = 1
        };
        OverlayNodeV1 newNode = node with { Version = node.Version + 1 };

        _list.Add(node);
        Assert.Single(_list);

        _list.Add(newNode);
        Assert.Single(_list);

        Assert.Equal(newNode, _list[0]);
    }

    [Fact]
    public void SkipUpdateVersion()
    {
        OverlayNodeV1 node = new()
        {
            Id = new PubED25519 { Key = Hash.CreateRandom() },
            Overlay = Hash.CreateRandom(),
            Version = 1
        };
        OverlayNodeV1 newNode = node with { Version = node.Version - 1 };

        _list.Add(node);
        Assert.Single(_list);

        _list.Add(newNode);
        Assert.Single(_list);

        Assert.Equal(node, _list[0]);
    }

    [Fact]
    public void RemoveOldestOnOverflow()
    {
        for (int i = 0; i < _list.Capacity; i++)
        {
            OverlayNodeV1 node = new()
            {
                Id = new PubED25519 { Key = Hash.CreateRandom() },
                Overlay = Hash.CreateRandom(),
                Version = 1 + i
            };

            _list.Add(node);
        }

        Assert.Equal(_list.Capacity, _list.Count);

        OverlayNodeV1 newNode = new()
        {
            Id = new PubED25519 { Key = Hash.CreateRandom() },
            Overlay = Hash.CreateRandom(),
            Version = 1 + _list.Count
        };
        _list.Add(newNode);

        Assert.Equal(_list.Capacity, _list.Count);
        Assert.Contains(newNode, _list);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void SkipAddOld(int version)
    {
        for (int i = 0; i < _list.Capacity; i++)
        {
            OverlayNodeV1 node = new()
            {
                Id = new PubED25519 { Key = Hash.CreateRandom() },
                Overlay = Hash.CreateRandom(),
                Version = 1 + i
            };

            _list.Add(node);
        }

        Assert.Equal(_list.Capacity, _list.Count);

        OverlayNodeV1 oldNode = new()
        {
            Id = new PubED25519 { Key = Hash.CreateRandom() },
            Overlay = Hash.CreateRandom(),
            Version = version
        };
        _list.Add(oldNode);

        Assert.Equal(_list.Capacity, _list.Count);
        Assert.DoesNotContain(oldNode, _list);
    }

    [Fact]
    public void UnorderedEquals()
    {
        OverlayNodeV1[] nodes = new OverlayNodeV1[_list.Capacity];

        for (int i = 0; i < _list.Capacity; i++)
        {
            OverlayNodeV1 node = new()
            {
                Id = new PubED25519 { Key = Hash.CreateRandom() },
                Overlay = Hash.CreateRandom(),
                Version = 1 + i
            };

            _list.Add(node);
            nodes[i] = node;
        }

        RandomNumberGenerator.Shuffle(nodes.AsSpan());
        Assert.True(_list.UnorderedEquals(nodes));

        nodes[0] = new()
        {
            Id = new PubED25519 { Key = Hash.CreateRandom() },
            Overlay = Hash.CreateRandom(),
            Version = 1
        };

        Assert.False(_list.UnorderedEquals(nodes));
        Assert.False(_list.UnorderedEquals([nodes[0]]));
    }
}