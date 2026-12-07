namespace NTon.Adnl.Connections.Quic.Interop;

/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_STATUS.html"/>
public readonly struct QuicStatus
{
    public int Status { get; }
    public bool IsSuccess { get; }
    public bool IsFail { get; }
    public QuicStatusCode Code { get; }
    public QuicStatus(int status)
    {
        Status = status;
        IsSuccess = OperatingSystem.IsWindows() ? status >= 0 : status <= 0;
        IsFail = !IsSuccess;
        Code = QuicStatusCodeExtension.GetCodeOrDefault(status);
    }
    public QuicStatus(QuicStatusCode statusCode)
    {
        Status = statusCode.ToStatus();
        IsSuccess = OperatingSystem.IsWindows() ? Status >= 0 : Status <= 0;
        IsFail = !IsSuccess;
        Code = statusCode;
    }
    public void ThrowIfFail()
    {
        if (IsFail)
            throw new MsQuicException(this);
    }
    public override string ToString() => $"{Code} ({Status})";
    public static implicit operator QuicStatus(int value) => new(value);
}