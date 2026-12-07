using Moq;
using NTon.Adnl.Crypto;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.Overlay.Tests.Broadcasts;

public abstract class ManagerBaseTest : IDisposable
{
    protected static PubOverlay OverlayId { get; } = new() { Name = Hash.CreateRandom() };
    protected static AdnlEd25519KeyPair SourceKeys { get; } = new();
    protected Mock<IOverlayPeer> SenderMock { get; }
    protected ShardOverlayConfig Config { get; } = new();
    protected Mock<IOverlayPrivacyRules> PrivacyRules { get; } = new();
    protected Mock<IShardOverlay> Overlay { get; }

    private static readonly PubED25519 PublicKey = new() { Key = Hash.CreateRandom() };
    private readonly BroadcastStats _simpleBroadcastStats = new();
    private readonly BroadcastStats _fecBroadcastStats = new();
    private bool _isDisposed;
    protected ManagerBaseTest()
    {
        SenderMock = new();
        SenderMock.SetupGet(x => x.PublicKey).Returns(PublicKey);
        SenderMock.SetupGet(x => x.SimpleBroadcastStats).Returns(_simpleBroadcastStats);
        SenderMock.SetupGet(x => x.FecBroadcastStats).Returns(_fecBroadcastStats);
        Overlay = new();
        Overlay.SetupGet(x => x.Config).Returns(Config);
        Overlay.SetupGet(x => x.PrivacyRules).Returns(PrivacyRules.Object);
    }
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    protected virtual void Dispose(bool disposing)
    {
        if (!_isDisposed)
        {
            _isDisposed = true;

            Overlay.VerifyNoOtherCalls();
            PrivacyRules.VerifyNoOtherCalls();
            SenderMock.VerifyNoOtherCalls();
        }
    }
}