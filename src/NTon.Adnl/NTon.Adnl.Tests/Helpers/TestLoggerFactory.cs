using NTon.Logging;

namespace NTon.Adnl.Tests.Helpers;

public sealed class TestLoggerFactory : ILoggerFactory
{
    public TestLogger Default { get; } = new();
    public ILogger CreateLogger(string _) => Default;
}