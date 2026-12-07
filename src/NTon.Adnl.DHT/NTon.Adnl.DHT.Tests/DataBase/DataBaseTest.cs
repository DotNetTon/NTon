using Moq;
using NTon.Adnl.DHT.TL;

namespace NTon.Adnl.DHT.Tests.DataBase;

public abstract class DataBaseTest : AdnlDhtBaseTest
{
    protected Mock<IDhtDataBaseDriver> Driver { get; } = new();
    protected DataBaseTest() => DhtServer.DataBase.Driver = Driver.Object;
    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();
        Driver.Verify(x => x.AddValue(It.IsAny<DhtValue>()));
    }
    protected override async ValueTask DisposeAsyncCore()
    {
        await base.DisposeAsyncCore().ConfigureAwait(false);

        Driver.Verify(x => x.Dispose());
        Driver.VerifyNoOtherCalls();
    }
}