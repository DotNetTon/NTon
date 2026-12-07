using NTon.Logging;

namespace NTon.FEC.Tests.Mocks;

public class FecReceiverMock(
    Hash transferId,
    IFecProtocol fecProtocol,
    int dataSize,
    ILoggerFactory? loggerFactory = null
) : FecReceiver(transferId, fecProtocol, dataSize, loggerFactory);