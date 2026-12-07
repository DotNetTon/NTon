using Moq;
using NTon.FEC.Tests.Mocks;
using NTon.FEC.TL;

namespace NTon.FEC.Tests;

public class FecTransmitterBaseTest
{
    public Mock<IFecType> FecType { get; } = new();
    public Mock<IFecProtocol> FecProtocol { get; } = new();
    public Mock<FecEncoderMock> Encoder { get; } = new();
    public Mock<IFecDecoder> Decoder { get; } = new();
    public FecTransmitterBaseTest()
    {
        FecType.SetupGet(x => x.FecProtocol).Returns(FecProtocol.Object);
        FecProtocol
            .Setup(x => x.GetDecoder(It.IsAny<int>()))
            .Returns(Decoder.Object);
        FecProtocol
            .Setup(x => x.GetEncoder(It.IsAny<ReadOnlyMemory<byte>>()))
            .Returns(Encoder.Object);
        FecProtocol
            .Setup(x => x.GetOti(It.IsAny<int>()))
            .Returns<int>(dataSize =>
            {
                FecRaptorQ fecType = new(dataSize);

                FecType.SetupGet(x => x.DataSize).Returns(fecType.DataSize);
                FecType.SetupGet(x => x.SymbolSize).Returns(fecType.SymbolSize);
                FecType.SetupGet(x => x.SymbolsCount).Returns(fecType.SymbolsCount);

                return FecType.Object;
            });
        Encoder.SetupGet(x => x.SymbolSize).Returns(IFecType.DefaultSymbolSize);
    }
}