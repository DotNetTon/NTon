using System.Runtime.InteropServices;

namespace NTon.Adnl.Connections.Quic.Interop;

/// <summary>
/// The structure used to configure the execution context of an application registration.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_REGISTRATION_CONFIG.html"/>
[StructLayout(LayoutKind.Sequential)]
public unsafe struct QuicRegistrationConfig
{
    /// <summary>
    /// An optional (may be NULL), null-terminated string describing the application that created the registration.
    /// This field is primarily used for debugging purposes.
    /// </summary>
    public sbyte* AppName;

    /// <inheritdoc cref="QuicExecutionProfile" path="/summary"/>
    public QuicExecutionProfile ExecutionProfile;
}