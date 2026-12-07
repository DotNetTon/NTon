namespace NTon.Logging;

public interface ILoggerFactory
{
    ILogger CreateLogger(string categoryName);
}