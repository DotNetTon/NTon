using System.Security.Cryptography;
using NTon.Adnl.Crypto;

namespace NTon.Adnl.Tests.Crypto;

public class BatchAesCounterTest
{
    private static readonly byte[] _key = Convert.FromHexString("02F8F2C4AE92C3E4EC214AB2DDB607F348C84798E05A4C55826AD2BF7A821056");
    private static readonly byte[] _iv = Convert.FromHexString("C45EC6F1E94B855044EA59CD59B9EBB3");

    [Theory]
    [InlineData("5634D0FE7679C9A9", "90492B9B06CB8CC6")]
    [InlineData("5634D0FE7679C9A95634D0FE7679C9A9", "90492B9B06CB8CC681A9C78FE6CBBFA0")]
    [InlineData("5634D0FE7679C9A95634D0FE7679C9A95634D0FE7679C9A9", "90492B9B06CB8CC681A9C78FE6CBBFA07B798902214749DD")]
    public void StaticData(string data, string encrypted)
    {
        byte[] originData = Convert.FromHexString(data);
        byte[] transformData = [.. originData];

        BatchAesCounter.Transform(transformData, _key, _iv);
        Assert.Equal(encrypted, Convert.ToHexString(transformData));

        BatchAesCounter.Transform(transformData, _key, _iv);
        Assert.True(transformData.SequenceEqual(originData));
    }

    [Theory]
    [InlineData(15)]
    [InlineData(17)]
    [InlineData(31)]
    [InlineData(33)]
    [InlineData(63)]
    [InlineData(65)]
    [InlineData(767)]
    [InlineData(769)]
    public void DynamicData(int bytesCount)
    {
        byte[] originData = RandomNumberGenerator.GetBytes(bytesCount);
        byte[] transformData = [.. originData];

        // encrypt
        BatchAesCounter.Transform(transformData, _key, _iv);

        // decrypt
        BatchAesCounter.Transform(transformData, _key, _iv);

        Assert.True(transformData.SequenceEqual(originData));
    }

    [Fact]
    public void TransformWithSharedKey()
    {
        byte[] sharedKey = Convert.FromHexString("02F8F2C4AE92C3E4EC214AB2DDB607F348C84798E05A4C55826AD2BF7A821056");
        byte[] checksum = Convert.FromHexString("C45EC6F1E94B855044EA59CD59B9EBB3C45EC6F1E94B855044EA59CD59B9EBB3");
        byte[] data = Convert.FromHexString("5634D0FE7679C9A95634D0FE7679C9A9");

        BatchAesCounter.TransformWithSharedKey(data, sharedKey, checksum);
        Assert.Equal("55914B4603B7B5EEB621A38A5A1A8376", Convert.ToHexString(data));

        // swap checksum and sharedKey params
        BatchAesCounter.TransformWithSharedKey(data, checksum, sharedKey);
        Assert.Equal("A7BC7F306FDBA1E74DF2AB03665FDE75", Convert.ToHexString(data));
    }
}