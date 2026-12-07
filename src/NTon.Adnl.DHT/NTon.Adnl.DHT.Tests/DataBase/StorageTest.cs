using Moq;
using NTon.Adnl.DHT.TL;

namespace NTon.Adnl.DHT.Tests.DataBase;

public class StorageTest : DataBaseTest
{
    [Fact]
    public async Task SaveToStorage()
    {
        await DhtServer.DataBase.SaveToStorage(TestContext.Current.CancellationToken);

        Driver.Verify(x => x.SaveAll(DhtServer.DataBase.Values, It.IsAny<CancellationToken>()));
    }

    [Fact]
    public async Task LoadFromStorage()
    {
        DhtValue dhtValue = DhtValue.CreateSigned(
            ServerKeys,
            ByteArray.Empty,
            DhtValue.MaxTTL,
            DhtKey.NameAddress
        );

        Driver.Setup(x => x.LoadAll(It.IsAny<CancellationToken>())).ReturnsAsync([
            dhtValue
        ]);
        await DhtServer.DataBase.LoadFromStorage(TestContext.Current.CancellationToken);

        Assert.Single(DhtServer.DataBase.Values);
        Assert.True(DhtServer.DataBase.TryGetValue(dhtValue.KeyDescription.Key, out _));
        Driver.Verify(x => x.LoadAll(It.IsAny<CancellationToken>()));
    }

    [Fact]
    public Task SaveToStorageWithoutDriver()
    {
        DhtServer.DataBase.Driver = null;
        Driver.Object.Dispose();

        return Assert.ThrowsAsync<InvalidOperationException>(
            () => DhtServer.DataBase.SaveToStorage(TestContext.Current.CancellationToken)
        );
    }

    [Fact]
    public Task LoadFromStorageWithoutDriver()
    {
        DhtServer.DataBase.Driver = null;
        Driver.Object.Dispose();

        return Assert.ThrowsAsync<InvalidOperationException>(
            () => DhtServer.DataBase.LoadFromStorage(TestContext.Current.CancellationToken)
        );
    }
}