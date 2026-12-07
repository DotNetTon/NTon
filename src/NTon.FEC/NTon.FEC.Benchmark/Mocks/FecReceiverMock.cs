using NTon.Logging;

namespace NTon.FEC.Benchmark.Mocks;

public class FecReceiverMock(
    Hash transferId,
    IFecProtocol fecProtocol,
    int dataSize,
    ILoggerFactory? loggerFactory = null
) : FecReceiver(transferId, fecProtocol, dataSize, loggerFactory);