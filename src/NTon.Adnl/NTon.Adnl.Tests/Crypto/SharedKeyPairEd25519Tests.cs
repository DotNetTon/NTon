using NTon.Adnl.Crypto;

namespace NTon.Adnl.Tests.Crypto;

public class SharedKeyPairEd25519Tests
{
    public static string PublicKey { get; } = "6AFA456C0D54E8962DA0C4C35EF3145344F63A87F5E2A8DAE0248ECF75720284";
    public static string PrivateKey { get; } = "B38078AAB7EF586076B54FCC3215BE0CFE57B228D0A7219CA7F43CAA94702004";
    public static string OtherPublicKey { get; } = "8DB6EB037F2140AD8B3E05489A381B87DFA42C739DDC7B86A1FD4A91F62196D6";
    public static string Checksum { get; } = "CF421ADF1C5ADED8FE627B29BB0896FDAC8E22E22DAEC04BF64D326931A938ED";

    [Fact]
    public void InitRandom()
    {
        AdnlEd25519KeyPair keys = new();

        Assert.True(keys.PublicKey.AsSpan().SequenceEqual(keys.PublicKey.AsSpan()));
    }

    [Fact]
    public void InitFromBytes()
    {
        AdnlEd25519KeyPair keys = new(Convert.FromHexString(PrivateKey));

        Assert.Equal(PublicKey, Convert.ToHexString(keys.PublicKey.AsSpan()));
    }

    [Fact]
    public void CreateAesCounter()
    {
        byte[] data = Convert.FromHexString("5634D0FE7679C9A95634D0FE7679C9A9");
        AdnlEd25519KeyPair keys = new(Convert.FromHexString(PrivateKey));
        AesCounter counter = keys.CreateAesCounter(
            Convert.FromHexString(OtherPublicKey),
            Convert.FromHexString(Checksum)
        );

        counter.Transform(data);
        Assert.Equal("C35F25CF0AD307FDE9983A0A940F7C45", Convert.ToHexString(data));
    }
}