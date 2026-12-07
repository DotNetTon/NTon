using Moq;
using NTon.Adnl.Overlay.TL;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.Overlay.Tests.PrivacyRules;

public class DefaultRulesTest : BaseTest
{
    private readonly OverlayPrivacyRules _rules = new(MaxUnauthSize);

    [Fact]
    public void UnauthSize()
    {
        Broadcast.Setup(x => x.GetDataSize()).Returns(MaxUnauthSize + 1);

        Assert.Equal(
            BroadcastCheckResult.Forbidden,
            _rules.CheckBroadcast(Broadcast.Object, OverlayId)
        );
        Assert.Equal(
            BroadcastCheckResult.Forbidden,
            _rules.CheckByAuthorizedKeys(Broadcast.Object, Source.GetHash())
        );

        Broadcast.VerifyGet(x => x.Source);
        Broadcast.VerifyGet(x => x.Certificate);
        Broadcast.Verify(x => x.GetDataSize());
        Broadcast.Verify(x => x.CertificateCheck(OverlayId));
        Certificate.VerifyGet(x => x.IssuedBy);
    }

    [Fact]
    public void FecDisallowed()
    {
        Broadcast.SetupGet(x => x.IsFec).Returns(true);

        Assert.Equal(
            BroadcastCheckResult.Forbidden,
            _rules.CheckBroadcast(Broadcast.Object, OverlayId)
        );
        Assert.Equal(
            BroadcastCheckResult.Forbidden,
            _rules.CheckByAuthorizedKeys(Broadcast.Object, Source.GetHash())
        );

        Broadcast.VerifyGet(x => x.Source);
        Broadcast.VerifyGet(x => x.Certificate);
        Broadcast.Verify(x => x.GetDataSize());
        Broadcast.VerifyGet(x => x.IsFec);
        Broadcast.Verify(x => x.CertificateCheck(OverlayId));
        Certificate.VerifyGet(x => x.IssuedBy);
    }

    [Fact]
    public void EmptyCertificate()
    {
        Broadcast.SetupGet(x => x.Certificate).Returns(OverlayEmptyCertificate.Instance);

        Assert.Equal(
            BroadcastCheckResult.NeedCheck,
            _rules.CheckBroadcast(Broadcast.Object, OverlayId)
        );
        Assert.Equal(
            BroadcastCheckResult.NeedCheck,
            _rules.CheckByAuthorizedKeys(Broadcast.Object, Source.GetHash())
        );

        Broadcast.VerifyGet(x => x.Source);
        Broadcast.VerifyGet(x => x.Certificate);
        Broadcast.Verify(x => x.GetDataSize());
        Broadcast.VerifyGet(x => x.IsFec);
    }

    [Theory]
    [InlineData(BroadcastCheckResult.Forbidden)]
    [InlineData(BroadcastCheckResult.NeedCheck)]
    [InlineData(BroadcastCheckResult.Allowed)]
    public void WithCertificate(BroadcastCheckResult certificateCheckResult)
    {
        Broadcast.Setup(x => x.CertificateCheck(It.IsAny<PubOverlay>())).Returns(certificateCheckResult);

        Assert.Equal(
            BroadcastCheckResult.NeedCheck,
            _rules.CheckBroadcast(Broadcast.Object, OverlayId)
        );
        Assert.Equal(
            BroadcastCheckResult.NeedCheck,
            _rules.CheckByAuthorizedKeys(Broadcast.Object, Source.GetHash())
        );

        Broadcast.VerifyGet(x => x.Source);
        Broadcast.VerifyGet(x => x.Certificate);
        Broadcast.Verify(x => x.GetDataSize());
        Broadcast.VerifyGet(x => x.IsFec);
        Broadcast.Verify(x => x.CertificateCheck(OverlayId));
        Certificate.VerifyGet(x => x.IssuedBy);
    }
}