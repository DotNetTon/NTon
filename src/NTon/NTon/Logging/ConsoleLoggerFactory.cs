namespace NTon.Logging;

public sealed class ConsoleLoggerFactory(LogLevel minLevel = LogLevel.Trace) : ILoggerFactory
{
    public ILogger CreateLogger(string categoryName) => new ConsoleLogger(categoryName, minLevel);
}