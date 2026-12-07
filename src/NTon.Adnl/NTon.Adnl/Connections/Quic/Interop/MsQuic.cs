using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace NTon.Adnl.Connections.Quic.Interop;

internal static unsafe partial class MsQuic
{
    private const string LibraryName = "libmsquic.so.2";

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/MsQuicClose.html"/>
    [LibraryImport(LibraryName)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial void MsQuicClose(QuicApiTable* quicApi);

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/MsQuicOpenVersion.html"/>
    [LibraryImport(LibraryName)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int MsQuicOpenVersion(uint version, out QuicApiTable* quicApi);
}