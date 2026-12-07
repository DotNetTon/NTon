using System.Net;
using System.Net.Security;
using NTon.Adnl.Connections.Quic.Interop;
using NTon.Adnl.Crypto;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;
using NTon.Logging;
using NTon.Utils;

namespace NTon.Adnl.Connections.Quic;

public class AdnlQuicServer : IDisposable
{
    public const string DefaultAlpn = "ton";
    public int StartTime { get; } = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    public AdnlEd25519KeyPair Keys { get; }
    public AdnlNode AdnlNode { get; private set; }
    public IPEndPoint LocalEndPoint { get; }
    public IPEndPoint? PublicEndPoint { get; private set; }
    public SslApplicationProtocol Alpn { get; }

    private readonly ILogger? _logger;
    private readonly QuicAddr _quicLocalEndPoint;
    private readonly MsQuicRegistrationFactory _registrationFactory = new();
    private readonly IMsQuicRegistration _registration;
    private readonly IMsQuicListener _listener;
    private bool _isDisposed;
    public AdnlQuicServer(AdnlQuicServerConfig config, ILoggerFactory? loggerFactory = null)
    {
        Keys = config.ServerKeys;
        LocalEndPoint = config.EndPoint.LocalEndPoint;
        PublicEndPoint = config.EndPoint.PublicEndPoint;
        AdnlNode = CreateNodeInfo(Keys.PublicKey, PublicEndPoint);
        Alpn = new(config.Alpn);

        _logger = loggerFactory?.CreateLogger(nameof(AdnlQuicServer));
        _quicLocalEndPoint = QuicAddr.FromIpEndPoint(LocalEndPoint);
        _registration = _registrationFactory.RegisterApi(GetType().Namespace ?? nameof(AdnlQuicServer));
        _registration.DefaultBufferSize = config.ReceiveBufferSize;
        _registration.ArrayPool = new FixedArrayPool<byte>(
            config.ReceiveBufferSize,
            config.ReceiveBufferPoolSize,
            _logger
        );
        _listener = _registration.CreateListener(Alpn, config.QuicSettings, loggerFactory);

        LoadCredential();
    }
    public async Task Start()
    {
        if (PublicEndPoint is null)
        {
            PublicEndPoint = await IcanhazipIPResolver.Instance.ResolveAsync(LocalEndPoint).ConfigureAwait(false);
            AdnlNode = CreateNodeInfo(Keys.PublicKey, PublicEndPoint);
        }

        _listener.Start(_quicLocalEndPoint);
        _logger?.Info(
            $"Server started at local '{LocalEndPoint}', public '{PublicEndPoint}' endpoints " +
            $"with public key hash '{AdnlNode.IdShort.Id.ToString(BytesEncoding.Base64)}'."
        );
    }
    public ValueTask<IMsQuicConnection> AcceptConnection(CancellationToken cancellationToken = default)
        => _listener.AcceptConnection(cancellationToken);
    public Task<IMsQuicConnection> ConnectTo(
        IPubCipherKey expectedPublicKey,
        IPEndPoint remoteEndPoint,
        CancellationToken cancellationToken = default
    ) => _listener.ConnectTo(expectedPublicKey.ToNativePublicKey(), remoteEndPoint, cancellationToken);
    private AdnlNode CreateNodeInfo(IPublicKey serverPublicKey, IPEndPoint? publicEndPoint = null)
    {
        IReadOnlyList<IAdnlAddress> addresses = [];

        if (publicEndPoint is not null)
        {
            if (publicEndPoint.Address.Equals(IPAddress.Any))
            {
                throw new ArgumentException(
                    $"The IP address of the '{publicEndPoint}' must not by Any.",
                    nameof(publicEndPoint)
                );
            }

            if (publicEndPoint.Port == 0)
            {
                throw new ArgumentException(
                    $"The port of the '{publicEndPoint}' must not be zero.",
                    nameof(publicEndPoint)
                );
            }

            addresses = [new QuicAddress(publicEndPoint)];
        }

        return new()
        {
            Id = serverPublicKey,
            AddressList = new()
            {
                Addresses = addresses,
                Version = StartTime,
                ReinitDate = StartTime
            }
        };
    }
    private unsafe void LoadCredential()
    {
        byte[] pfxData = Keys.CreatePkcs12(DefaultAlpn);
        const QuicCredentialFlags flags =
            QuicCredentialFlags.NoCertificateValidation |
            QuicCredentialFlags.IndicateCertificateReceived |
            QuicCredentialFlags.UsePortableCertificates |
            QuicCredentialFlags.UseRpk;

        fixed (byte* passwordPrt = Array.Empty<byte>())
        fixed (byte* pfxHandle = pfxData)
        {
            QuicCertificateData certificateData = new()
            {
                Pkcs12 = new()
                {
                    Asn1Blob = pfxHandle,
                    Asn1BlobLength = (uint)pfxData.Length,
                    PrivateKeyPassword = (sbyte*)passwordPrt
                }
            };

            LoadListenerCredential(flags, certificateData);
            LoadClientCredential(flags, certificateData);
        }
    }
    private unsafe void LoadListenerCredential(QuicCredentialFlags flags, QuicCertificateData certificateData)
    {
        flags |= QuicCredentialFlags.RequireClientAuthentication;
        _listener.ListenerConfiguration.LoadCredential(new()
        {
            Type = QuicCredentialType.CertificatePkcs12,
            Flags = flags,
            Data = &certificateData
        });
    }
    private unsafe void LoadClientCredential(QuicCredentialFlags flags, QuicCertificateData certificateData)
    {
        flags |= QuicCredentialFlags.Client;
        _listener.ConnectionConfiguration.LoadCredential(new()
        {
            Type = QuicCredentialType.CertificatePkcs12,
            Flags = flags,
            Data = &certificateData
        });
    }
    public void Dispose()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;

            _listener.Dispose();
            _registration.Dispose();
            _registrationFactory.Dispose();
        }

        GC.SuppressFinalize(this);
    }
}