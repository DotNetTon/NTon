namespace NTon.FEC.Benchmark.Mocks;

public class TransfersCollectionMock : TransfersCollection<FecReceiverMock, Hash>
{
    public override FecReceiverMock ValueFactory(Hash argument) => new(argument, TonRaptorQ.Instance, 128);
    public override DateTime GetExpirationTime(FecReceiverMock value) => DateTime.UtcNow;
}