using NTon.Adnl.Crypto;

namespace NTon.Adnl.Tests.Crypto;

public class AesCounterTest
{
    private static readonly byte[] _key = Convert.FromHexString("02F8F2C4AE92C3E4EC214AB2DDB607F348C84798E05A4C55826AD2BF7A821056");
    private static readonly byte[] _iv = Convert.FromHexString("C45EC6F1E94B855044EA59CD59B9EBB3");
    private readonly AesCounter _counter1;
    private readonly AesCounter _counter2;
    public AesCounterTest()
    {
        _counter1 = new(_key.AsSpan(), _iv.AsSpan());
        _counter2 = new(_key.AsSpan(), _iv.AsSpan());
    }

    [Theory]
    [InlineData("5634D0FE7679C9A9", "90492B9B06CB8CC6")]
    [InlineData("5634D0FE7679C9A95634D0FE7679C9A9", "90492B9B06CB8CC681A9C78FE6CBBFA0")]
    [InlineData("5634D0FE7679C9A95634D0FE7679C9A95634D0FE7679C9A9", "90492B9B06CB8CC681A9C78FE6CBBFA07B798902214749DD")]
    public void SingleTransform(string data, string encrypted)
    {
        byte[] originData = Convert.FromHexString(data);
        byte[] transformData = [.. originData];

        _counter1.Transform(transformData);
        Assert.Equal(encrypted, Convert.ToHexString(transformData));

        _counter2.Transform(transformData);
        Assert.True(transformData.SequenceEqual(originData));
    }

    [Theory]
    [InlineData("5634D0FE7679C9A9", "90492B9B06CB8CC6")]
    [InlineData("5634D0FE7679C9A95634D0FE7679C9A9", "90492B9B06CB8CC681A9C78FE6CBBFA0")]
    [InlineData("5634D0FE7679C9A95634D0FE7679C9A95634D0FE7679C9A9", "90492B9B06CB8CC681A9C78FE6CBBFA07B798902214749DD")]
    public void MultipleTransform(string data, string encrypted)
    {
        int dataIndex = data.Length / 2;
        int encryptedIndex = encrypted.Length / 2;

        SingleTransform(data[..dataIndex], encrypted[..encryptedIndex]);
        SingleTransform(data[dataIndex..], encrypted[encryptedIndex..]);
    }

    [Fact]
    public void CreateFromSharedKey()
    {
        byte[] sharedKey = Convert.FromHexString("02F8F2C4AE92C3E4EC214AB2DDB607F348C84798E05A4C55826AD2BF7A821056");
        byte[] checksum = Convert.FromHexString("C45EC6F1E94B855044EA59CD59B9EBB3C45EC6F1E94B855044EA59CD59B9EBB3");
        string dataString = "5634D0FE7679C9A95634D0FE7679C9A9";
        byte[] data = Convert.FromHexString(dataString);

        AesCounter counter = AesCounter.CreateFromSharedKey(sharedKey, checksum);
        counter.Transform(data);
        Assert.Equal("55914B4603B7B5EEB621A38A5A1A8376", Convert.ToHexString(data));

        // swap checksum and sharedKey params
        counter = AesCounter.CreateFromSharedKey(checksum, sharedKey);
        counter.Transform(data);
        Assert.Equal("A7BC7F306FDBA1E74DF2AB03665FDE75", Convert.ToHexString(data));
    }
}