namespace NTon.Logging;

public sealed class ConsoleLogger(string categoryName, LogLevel minLevel = LogLevel.Trace) : ILogger
{
    private static readonly Lock Lock = new();
    public void Log(LogLevel level, string message, Exception? exception = null)
    {
        if (level < minLevel || level == LogLevel.None)
            return;

        lock (Lock)
        {
            Console.ForegroundColor = GetColor(level);

            string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            Console.Write($"[{time}] [{level}] [{categoryName}] ");
            Console.WriteLine(message);

            if (exception is not null)
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine(exception);
            }

            Console.ResetColor();
        }
    }
    private static ConsoleColor GetColor(LogLevel level) => level switch
    {
        LogLevel.Trace => ConsoleColor.DarkGray,
        LogLevel.Debug => ConsoleColor.Gray,
        LogLevel.Info => ConsoleColor.White,
        LogLevel.Warn => ConsoleColor.Yellow,
        LogLevel.Error => ConsoleColor.Red,
        LogLevel.Crit => ConsoleColor.Magenta,
        _ => ConsoleColor.White
    };
}