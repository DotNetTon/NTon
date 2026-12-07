using System.Runtime.InteropServices;

namespace NTon.Adnl.Connections.Quic.Interop;

internal abstract class MsQuicComponent : SafeHandle
{
    public override bool IsInvalid => handle == nint.Zero;
    public IMsQuicApi Api { get; }
    public unsafe QuicHandle* Handle
    {
        get;
        protected set
        {
            SetHandle((nint)value);
            field = value;
        }
    }
    protected GCHandle Context;
    protected MsQuicComponent(IMsQuicApi api) : base(0, true)
    {
        Api = api;
        Context = GCHandle.Alloc(this, GCHandleType.Weak);
    }
    protected override unsafe bool ReleaseHandle()
    {
        Handle = null;

        if (Context.IsAllocated)
            Context.Free();

        return true;
    }
}