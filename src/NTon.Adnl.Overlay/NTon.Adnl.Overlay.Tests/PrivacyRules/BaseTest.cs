using Moq;
using NTon.Adnl.Overlay.TL;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.Overlay.Tests.PrivacyRules;

public abstract class BaseTest : IDisposable
{
    protected const int MaxUnauthSize = 768;
    protected const int MaxAuthSize = 1500;
    protected static PubOverlay OverlayId { get; } = new() { Name = Hash.CreateRandom() };
    protected Mock<IOverlayBroadcast> Broadcast { get; } = new();
    protected Mock<IVerifiableOverlayCertificate> Certificate { get; } = new();
    protected PubED25519 Source { get; } = new() { Key = Hash.CreateRandom() };
    protected PubED25519 Issuer { get; } = new() { Key = Hash.CreateRandom() };

    private bool _isDisposed;
    protected BaseTest()
    {
        Broadcast.SetupGet(x => x.Source).Returns(Source);
        Broadcast.SetupGet(x => x.IsFec).Returns(false);
        Broadcast.SetupGet(x => x.Certificate).Returns(Certificate.Object);
        Broadcast.Setup(x => x.GetDataSize()).Returns(MaxUnauthSize);
        Broadcast.Setup(x => x.CertificateCheck(It.IsAny<PubOverlay>())).Returns(BroadcastCheckResult.Allowed);

        Certificate.SetupGet(x => x.IssuedBy).Returns(Issuer);
    }
    public void Dispose()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;
            Broadcast.VerifyNoOtherCalls();
            Certificate.VerifyNoOtherCalls();
        }

        GC.SuppressFinalize(this);
    }
}