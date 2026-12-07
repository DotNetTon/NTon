using Moq;
using NTon.Adnl.Overlay.TL;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.Overlay.Tests.PrivacyRules;

public class AuthorizedIssuerTest : BaseTest
{
    private readonly OverlayPrivacyRules _rules;
    public AuthorizedIssuerTest()
    {
        Dictionary<Hash, int> authorizedKeys = [];
        authorizedKeys.Add(Issuer.GetHash(), MaxAuthSize);

        _rules = new(MaxUnauthSize, OverlayCertificateFlag.None, authorizedKeys);
        Broadcast.Setup(x => x.GetDataSize()).Returns(MaxAuthSize);
    }

    [Fact]
    public void UnauthSize()
    {
        Broadcast.Setup(x => x.GetDataSize()).Returns(MaxAuthSize + 1);

        Assert.Equal(
            BroadcastCheckResult.Forbidden,
            _rules.CheckBroadcast(Broadcast.Object, OverlayId)
        );
        Assert.Equal(
            BroadcastCheckResult.Forbidden,
            _rules.CheckByAuthorizedKeys(Broadcast.Object, Issuer.GetHash())
        );

        Broadcast.VerifyGet(x => x.Source);
        Broadcast.VerifyGet(x => x.Certificate);
        Broadcast.Verify(x => x.GetDataSize());
        Broadcast.Verify(x => x.CertificateCheck(OverlayId));
        Certificate.VerifyGet(x => x.IssuedBy);
    }

    [Fact]
    public void FecAllowed()
    {
        Broadcast.SetupGet(x => x.IsFec).Returns(true);

        Assert.Equal(
            BroadcastCheckResult.Allowed,
            _rules.CheckBroadcast(Broadcast.Object, OverlayId)
        );
        Assert.Equal(
            BroadcastCheckResult.Allowed,
            _rules.CheckByAuthorizedKeys(Broadcast.Object, Issuer.GetHash())
        );

        Broadcast.VerifyGet(x => x.Source);
        Broadcast.VerifyGet(x => x.Certificate);
        Broadcast.Verify(x => x.GetDataSize());
        Broadcast.Verify(x => x.CertificateCheck(OverlayId));
        Certificate.VerifyGet(x => x.IssuedBy);
    }

    [Fact]
    public void DisallowCertificate()
    {
        Broadcast.SetupGet(x => x.Certificate).Returns(Certificate.Object);
        Broadcast.Setup(x => x.CertificateCheck(It.IsAny<PubOverlay>())).Returns(BroadcastCheckResult.Forbidden);

        Assert.Equal(
            BroadcastCheckResult.Forbidden,
            _rules.CheckBroadcast(Broadcast.Object, OverlayId)
        );
        Assert.Equal(
            BroadcastCheckResult.Allowed,
            _rules.CheckByAuthorizedKeys(Broadcast.Object, Issuer.GetHash())
        );

        Broadcast.VerifyGet(x => x.Source);
        Broadcast.VerifyGet(x => x.Certificate);
        Broadcast.Verify(x => x.GetDataSize());
        Broadcast.Verify(x => x.CertificateCheck(OverlayId));
        Certificate.VerifyGet(x => x.IssuedBy);
    }

    [Theory]
    [InlineData(BroadcastCheckResult.NeedCheck)]
    [InlineData(BroadcastCheckResult.Allowed)]
    public void WithCertificate(BroadcastCheckResult certificateCheckResult)
    {
        Broadcast.SetupGet(x => x.Certificate).Returns(Certificate.Object);
        Broadcast.Setup(x => x.CertificateCheck(It.IsAny<PubOverlay>())).Returns(certificateCheckResult);

        Assert.Equal(
            certificateCheckResult,
            _rules.CheckBroadcast(Broadcast.Object, OverlayId)
        );
        Assert.Equal(
            BroadcastCheckResult.Allowed,
            _rules.CheckByAuthorizedKeys(Broadcast.Object, Issuer.GetHash())
        );

        Broadcast.VerifyGet(x => x.Source);
        Broadcast.VerifyGet(x => x.Certificate);
        Broadcast.Verify(x => x.GetDataSize());
        Broadcast.Verify(x => x.CertificateCheck(OverlayId));
        Certificate.VerifyGet(x => x.IssuedBy);
    }
}