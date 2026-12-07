using NTon.TLB;
using NTon.TLB.Cells;
using NTon.TLB.Cells.Exotic;

namespace NTon.Tests.CellsTest;

public class CellEqualityTest
{
    private readonly HashSet<Cell> _hashSet = new(2);

    [Fact]
    public void ByType()
    {
        CellBuilder builder = Cell.BeginCell();
        builder.StoreUInt8(1);
        builder.StoreUInt8(1);
        builder.StoreSchema(Hash.CreateRandom());
        builder.StoreUInt16(1);

        Cell cell1 = builder.EndCell(levelMask: 1);
        PrunedCell cell2 = PrunedCell.FromHash(cell1.GetHash(), 1, 1);

        Assert.NotEqual(cell2.Type, cell1.Type);
        Assert.NotEqual(cell2.IsExotic, cell1.IsExotic);
        Assert.Equal(cell2.HasHashes, cell1.HasHashes);
        Assert.Equal(cell2.LevelMask, cell1.LevelMask);
        Assert.Equal(cell2.IsAugmented, cell1.IsAugmented);
        Assert.Equal(cell2.BitsCount, cell1.BitsCount);
        Assert.NotEqual(cell2.Payload, cell1.Payload);
        Assert.Equal(cell2.Refs, cell1.Refs);
        Assert.Equal(cell2.GetHash(), cell1.GetHash());
        Assert.NotEqual(cell2.GetDepth(), cell1.GetDepth());
        Assert.NotEqual(cell2, cell1);

        Assert.True(_hashSet.Add(cell2));
        Assert.True(_hashSet.Add(cell1));
    }

    [Fact]
    public void ByHasHashes()
    {
        Cell cell1 = new(ReadOnlyMemory<byte>.Empty);
        Cell cell2 = new(ReadOnlyMemory<byte>.Empty) { HasHashes = true };

        Assert.Equal(cell1.Type, cell2.Type);
        Assert.Equal(cell1.IsExotic, cell2.IsExotic);
        Assert.NotEqual(cell1.HasHashes, cell2.HasHashes);
        Assert.Equal(cell1.LevelMask, cell2.LevelMask);
        Assert.Equal(cell1.IsAugmented, cell2.IsAugmented);
        Assert.Equal(cell1.BitsCount, cell2.BitsCount);
        Assert.Equal(cell1.Payload, cell2.Payload);
        Assert.Equal(cell1.Refs, cell2.Refs);
        Assert.Equal(cell1.GetHash(), cell2.GetHash());
        Assert.Equal(cell1.GetDepth(), cell2.GetDepth());
        Assert.NotEqual(cell1, cell2);

        Assert.Equal(cell1.GetHashCode(), cell2.GetHashCode());
        Assert.True(_hashSet.Add(cell1));
        Assert.True(_hashSet.Add(cell2));
    }

    [Fact]
    public void ByLevelMask()
    {
        Hash dataHash = Hash.CreateRandom();
        Cell cell1 = PrunedCell.FromHash(dataHash, 1, 1);
        Cell cell2 = PrunedCell.FromHash(dataHash, 2, 1);

        Assert.Equal(cell1.Type, cell2.Type);
        Assert.Equal(cell1.IsExotic, cell2.IsExotic);
        Assert.Equal(cell1.HasHashes, cell2.HasHashes);
        Assert.NotEqual(cell1.LevelMask, cell2.LevelMask);
        Assert.Equal(cell1.IsAugmented, cell2.IsAugmented);
        Assert.Equal(cell1.BitsCount, cell2.BitsCount);
        Assert.NotEqual(cell1.Payload, cell2.Payload);
        Assert.Equal(cell1.Refs, cell2.Refs);
        Assert.Equal(cell1.GetHash(), cell2.GetHash());
        Assert.Equal(cell1.GetDepth(), cell2.GetDepth());
        Assert.NotEqual(cell1, cell2);

        Assert.Equal(cell1.GetHashCode(), cell2.GetHashCode());
        Assert.True(_hashSet.Add(cell1));
        Assert.True(_hashSet.Add(cell2));
    }

    [Fact]
    public void ByDepth()
    {
        Hash dataHash = Hash.CreateRandom();
        Cell cell1 = PrunedCell.FromHash(dataHash, 1, 1);
        Cell cell2 = PrunedCell.FromHash(dataHash, 1, 2);

        Assert.Equal(cell1.Type, cell2.Type);
        Assert.Equal(cell1.IsExotic, cell2.IsExotic);
        Assert.Equal(cell1.HasHashes, cell2.HasHashes);
        Assert.Equal(cell1.LevelMask, cell2.LevelMask);
        Assert.Equal(cell1.IsAugmented, cell2.IsAugmented);
        Assert.Equal(cell1.BitsCount, cell2.BitsCount);
        Assert.NotEqual(cell1.Payload, cell2.Payload);
        Assert.Equal(cell1.Refs, cell2.Refs);
        Assert.Equal(cell1.GetHash(), cell2.GetHash());
        Assert.NotEqual(cell1.GetDepth(), cell2.GetDepth());
        Assert.NotEqual(cell1, cell2);

        Assert.Equal(cell1.GetHashCode(), cell2.GetHashCode());
        Assert.True(_hashSet.Add(cell1));
        Assert.True(_hashSet.Add(cell2));
    }

    [Fact]
    public void ByCopyCell()
    {
        Hash dataHash = Hash.CreateRandom();
        Cell cell1 = PrunedCell.FromHash(dataHash, 1, 1);
        Cell cell2 = PrunedCell.FromHash(dataHash, cell1.LevelMask, cell1.GetDepth());

        Assert.Equal(cell1.Type, cell2.Type);
        Assert.Equal(cell1.IsExotic, cell2.IsExotic);
        Assert.Equal(cell1.HasHashes, cell2.HasHashes);
        Assert.Equal(cell1.LevelMask, cell2.LevelMask);
        Assert.Equal(cell1.IsAugmented, cell2.IsAugmented);
        Assert.Equal(cell1.BitsCount, cell2.BitsCount);
        Assert.Equal(cell1.Payload, cell2.Payload);
        Assert.Equal(cell1.Refs, cell2.Refs);
        Assert.Equal(cell1.GetHash(), cell2.GetHash());
        Assert.Equal(cell1.GetDepth(), cell2.GetDepth());
        Assert.Equal(cell1, cell2);

        Assert.Equal(cell1.GetHashCode(), cell2.GetHashCode());
        Assert.True(_hashSet.Add(cell1));
        Assert.False(_hashSet.Add(cell2));
    }

    [Fact]
    public void ByAllHashes()
    {
        Cell cell1 = Cell.FromBase64("te6ccgECIQEAAuQAIgWBcAIBAihIAQHdF3VnVTfeVVr8kMNTNEbLvQT6yBcYTmg7DRJahwm00wAQIgEgAwQiASAFBihIAQHCGLCBtL4zwXJVb73Mokekx5B2W9E6aIPiWa74RYtoDQAPKEgBAXnwQUs3Nug0y0ZhQcWt0hrUo2NWl7bPmvKszvnfojGOAA4iASAHCCIBIAkKKEgBAXvhUgeqTJq3OhoeGXQyBKcCxLVgeUreI3LTZ5UpR/DxAA0oSAEBGe0eqHeX/URKxnrafIucWXzXAAwGp10kLvWjWSP98oAADCIBIAsMKEgBAa7fLSDt3S3R1C6Xv+AS4DQQaRjXaUN6sB4lMrZLdNYyAAoiASANDiIBIA8QKEgBATManRkiv3Uqd3j6LIUXdMU82KLeqEx7hER+QxC+toPhAAoiASAREihIAQEZC0W7srAT5TJDs+ZmsauBTMc/4IB8PN1fRFadjYPh3AAIIgEgExQoSAEBonCAx2tFjFj0PzV3/IwCEsFSphy/NACNBIxPjzgCkTcABShIAQGFnybv+Nt0ALnjW1Wt3RY2pkzeyfrERtEfeRojs0VIewAFIgEgFRYoSAEBBJGiu90oeYco/VX4iM4Kq56hWOi7M1Lr2I4P5ldnpcYAAiIBIBcYKEgBAUy3FbgqFYbQHdSSGdwviLdCNx4GD1NTN5Q+3qdJMOfwAAEiASAZGihIAQEI2WzYC7C7W52opFkHq9NINjCRYfArj9IEA1k1ihS0QAABIgEgGxwoSAEB6w0teVc7FzNmjf2zyDo0Jc6s0sEApvA37j8i4E0+wEQAACICcR0eIgFYHyAoSAEBnMqo0GXEktpOjPmO2kYfbAwSeKr9kvFTOvwM1ht6GKAAAABfuw25ibNZWW54bZmqgpcJU4SJ6eDx7NZtjSoHz+2HzQVZefAAABqb2gOAABsUJuOgKEgBAT78Gboe1p81Fih91qgrCVjGu9MW8wVJoUwYHzVVyltIAAA=");
        Cell cell2 = Cell.FromBase64("te6ccgECGwEAAmMAIgWBcAIBAihIAQHdF3VnVTfeVVr8kMNTNEbLvQT6yBcYTmg7DRJahwm00wAQIgEgAwQiASAFBihIAQHCGLCBtL4zwXJVb73Mokekx5B2W9E6aIPiWa74RYtoDQAPIgEgBwgoSAEBCNwBignCjOxXNMH6y+VegnfffevZGptpHRV5+lMHWjkADiIBIAkKKEgBAR1oUNVg/v0YsguT8jJ8RhLv/CMGZqHWeCfuGzY+15ibAA0iASALDChIAQGz5BY9zAf3YJZYNOgirsPNbr6jzv6QJabMhY62yQR1+QAMKEgBAXcxGAyHlagvON0zDH4V7b6lI+4VZLv6u6ArjzK2QDZxAAsiASANDiIBIA8QKEgBAY07z7/x0lsOJZhr8/GDAkslg4EuVTfLQ34f6Z7tCNcWAAkoSAEBbyXeFJ8sx3LCYxcXa0IzdYEQ+Z4+x2LS4K+KKNW7E7kACCIBIBESKEgBAd94226h0X6oz7p4/tM/+W5axl+GY3O9Ns4kGw4859g3AAYiASATFChIAQElIExSIoFoOqeMpkrncYrSkCPkxPA1UkXxxlzklK/8/gAGIgFYFRYoSAEBRadn2Opiieaqpw5br2azwg5eKMtG5uLlPodXxy6cdMoAAiIBIBcYIgEgGRooSAEB9WP/ybxj8SBi72abO92619WJMW5K8XmCCLWjEJJI6voAAABgvLqZaCOvukDoyLUTR6JLsQPB7cThV6Z/rZnrAQwzIfQ3nHNAAABqb2gOAABsUJuOKEgBAXnEsk2rxyD7MacvINbxCeIFVZy3geEt7J5nYzyzGsfzAAA=");

        Assert.Equal(cell1.Type, cell2.Type);
        Assert.Equal(cell1.IsExotic, cell2.IsExotic);
        Assert.Equal(cell1.HasHashes, cell2.HasHashes);
        Assert.Equal(cell1.LevelMask, cell2.LevelMask);
        Assert.Equal(cell1.IsAugmented, cell2.IsAugmented);
        Assert.Equal(cell1.BitsCount, cell2.BitsCount);
        Assert.Equal(cell1.Payload, cell2.Payload);
        Assert.NotEqual(cell1.Refs, cell2.Refs);
        Assert.Equal(cell1.GetHash(), cell2.GetHash());
        Assert.Equal(cell1.GetDepth(), cell2.GetDepth());
        Assert.NotEqual(cell1.GetHash(1), cell2.GetHash(1));
        Assert.NotEqual(cell1.GetDepth(1), cell2.GetDepth(1));
        Assert.NotEqual(cell1, cell2);

        Assert.Equal(cell1.GetHashCode(), cell2.GetHashCode());
        Assert.True(_hashSet.Add(cell1));
        Assert.True(_hashSet.Add(cell2));
    }
}