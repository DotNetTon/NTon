using NTon.Base.TLB.Shard;

namespace NTon.Tests.TLBSchemas;

public class ShardIdentTest
{
    private static readonly ShardIdent Shard80 = new() { ShardPrefixBits = 0, ShardPrefix = 0 };
    private static readonly ShardIdent ShardC0 = new() { ShardPrefixBits = 1, ShardPrefix = 1UL << 63 };
    private static readonly ShardIdent Shard40 = new() { ShardPrefixBits = 1, ShardPrefix = 0 };
    private static readonly ShardIdent Shard60 = new() { ShardPrefixBits = 2, ShardPrefix = 0x40UL << 56 };
    private static readonly ShardIdent Shard54 = new() { ShardPrefixBits = 5, ShardPrefix = 0x50UL << 56 };
    private static readonly ShardIdent ShardFFC0 = new() { ShardPrefixBits = 9, ShardPrefix = 0xFF80UL << 48 };
    private static readonly ShardIdent Shard0040 = new() { ShardPrefixBits = 9, ShardPrefix = 0 };
    private static readonly ShardIdent Shard64C0 = new() { ShardPrefixBits = 9, ShardPrefix = 0x6480UL << 48 };

    [Fact]
    public void ShardId()
    {
        Assert.Equal(1L << 63, Shard80.ShardId);
        Assert.Equal(0xC0L << 56, ShardC0.ShardId);
        Assert.Equal(0x40L << 56, Shard40.ShardId);
        Assert.Equal(0x60L << 56, Shard60.ShardId);
        Assert.Equal(0x54L << 56, Shard54.ShardId);
        Assert.Equal(0xFFC0L << 48, ShardFFC0.ShardId);
        Assert.Equal(0x0040L << 48, Shard0040.ShardId);
        Assert.Equal(0x64C0L << 48, Shard64C0.ShardId);
    }

    [Fact]
    public void IdentFromShardId()
    {
        Assert.Equal(Shard80, new ShardIdent(Shard80.ShardId));
        Assert.Equal(ShardC0, new ShardIdent(ShardC0.ShardId));
        Assert.Equal(Shard40, new ShardIdent(Shard40.ShardId));
        Assert.Equal(Shard60, new ShardIdent(Shard60.ShardId));
        Assert.Equal(Shard54, new ShardIdent(Shard54.ShardId));
        Assert.Equal(ShardFFC0, new ShardIdent(ShardFFC0.ShardId));
        Assert.Equal(Shard0040, new ShardIdent(Shard0040.ShardId));
        Assert.Equal(Shard64C0, new ShardIdent(Shard64C0.ShardId));
    }

    [Fact]
    public void GetParentShard()
    {
        Assert.Equal(0x40L << 56, Shard60.GetParentShard());
        Assert.Equal(1L << 63, Shard40.GetParentShard());
        Assert.Equal(1L << 63, ShardC0.GetParentShard());
        Assert.Equal(0L, Shard80.GetParentShard());
    }

    [Fact]
    public void GetChildShard()
    {
        Assert.Equal(Shard40.ShardId, Shard80.GetChildShard(false));
        Assert.Equal(ShardC0.ShardId, Shard80.GetChildShard(true));
        Assert.Equal(Shard60.ShardId, Shard40.GetChildShard(false));
    }

    [Fact]
    public void ContainsAccountShort()
    {
        Assert.True(Shard80.ContainsAccount(Address.Zero));
        Assert.False(ShardC0.ContainsAccount(Address.Zero));
        Assert.True(Shard40.ContainsAccount(Address.Zero));
        Assert.False(Shard60.ContainsAccount(Address.Zero));

        Address address = Address.FromString("0:FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF");
        Assert.True(Shard80.ContainsAccount(address));
        Assert.True(ShardC0.ContainsAccount(address));
        Assert.False(Shard40.ContainsAccount(address));
        Assert.False(Shard60.ContainsAccount(address));

        address = Address.FromString("0:1FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF");
        Assert.True(Shard80.ContainsAccount(address));
        Assert.False(ShardC0.ContainsAccount(address));
        Assert.True(Shard40.ContainsAccount(address));
        Assert.False(Shard60.ContainsAccount(address));

        address = Address.FromString("0:7FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF");
        Assert.True(Shard80.ContainsAccount(address));
        Assert.False(ShardC0.ContainsAccount(address));
        Assert.True(Shard40.ContainsAccount(address));
        Assert.True(Shard60.ContainsAccount(address));
    }

    [Fact]
    public void ContainsAccountLong()
    {
        Assert.False(ShardFFC0.ContainsAccount(Address.Zero)); 
        Assert.True(Shard0040.ContainsAccount(Address.Zero));  
        Assert.False(Shard64C0.ContainsAccount(Address.Zero));

        Address address = Address.FromString("0:FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF");
        Assert.True(ShardFFC0.ContainsAccount(address));
        Assert.False(Shard0040.ContainsAccount(address));
        Assert.False(Shard0040.ContainsAccount(address));

        address = Address.FromString("0:004FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF");
        Assert.False(ShardFFC0.ContainsAccount(address));
        Assert.True(Shard0040.ContainsAccount(address));
        Assert.False(Shard64C0.ContainsAccount(address));

        address = Address.FromString("0:64FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF");
        Assert.False(ShardFFC0.ContainsAccount(address));
        Assert.False(Shard0040.ContainsAccount(address));
        Assert.True(Shard64C0.ContainsAccount(address));
    }
}