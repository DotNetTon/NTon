using NTon.Logging;

namespace NTon.FEC.Tests.Mocks;

public class FecSenderMock(
    Hash transferId,
    IFecProtocol fecProtocol,
    ReadOnlyMemory<byte> data,
    ILoggerFactory? loggerFactory = null
) : FecSender(transferId, fecProtocol, data, loggerFactory);