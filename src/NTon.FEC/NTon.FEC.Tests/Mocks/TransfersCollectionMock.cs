namespace NTon.FEC.Tests.Mocks;

public class TransfersCollectionMock(int bucketsCount = 32)
    : TransfersCollection<FecReceiverMock, Hash>(bucketsCount)
{
    public override FecReceiverMock ValueFactory(Hash argument)
        => new(argument, TonRaptorQ.Instance, 128);
    public override DateTime GetExpirationTime(FecReceiverMock value) => DateTime.UtcNow;
}