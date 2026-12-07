using System.Runtime.InteropServices;

namespace NTon.Adnl.Connections.Quic.Interop;

public unsafe class MsQuicRegistrationFactory : SafeHandle
{
    private const int MsQuicVersion = 2;
    public Version Version { get; }
    public override bool IsInvalid => handle == IntPtr.Zero;

    private readonly MsQuicApi _api;
    private QuicApiTable* _apiTable;
    public MsQuicRegistrationFactory() : base(0, true)
    {
        QuicStatus status = MsQuic.MsQuicOpenVersion(MsQuicVersion, out QuicApiTable* apiTable);
        status.ThrowIfFail();

        _apiTable = apiTable;
        _api = new MsQuicApi(apiTable);
        Version = GetVersion();
        SetHandle((nint)apiTable);
    }
    private Version GetVersion()
    {
        uint paramSize = 4 * sizeof(uint);
        uint* version = stackalloc uint[4];
        QuicStatus status = _apiTable->GetParam(null, (uint)QuicParamGlobal.LibraryVersion, &paramSize, version);
        status.ThrowIfFail();

        return new Version((int)version[0], (int)version[1], (int)version[2], (int)version[3]);
    }
    public IMsQuicRegistration RegisterApi(string name, QuicExecutionProfile executionProfile = default)
    {
        _api.RegistrationOpen(
            this,
            name,
            executionProfile,
            out QuicHandle* registration
        ).ThrowIfFail();

        return new MsQuicRegistration(_api, registration);
    }
    protected override bool ReleaseHandle()
    {
        MsQuic.MsQuicClose(_apiTable);
        _apiTable = null;
        SetHandle(IntPtr.Zero);

        return true;
    }
}