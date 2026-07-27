// TODO: define the 'LogLevel' enum

public enum LogLevel
{
    Unknown,
    Trace,
    Debug,
    Info = 4,
    Warning,
    Error,
    Fatal = 42
}

static class LogLine
{
    private static readonly Dictionary<LogLevel, string> LogLevelPrefixMsg = new()
    {
        [LogLevel.Unknown] = string.Empty,
        [LogLevel.Trace] = "[TRC]",
        [LogLevel.Debug] = "[DBG]",
        [LogLevel.Info] = "[INF]",
        [LogLevel.Warning] = "[WRN]",
        [LogLevel.Error] = "[ERR]",
        [LogLevel.Fatal] = "[FTL]"
    };

    public static LogLevel ParseLogLevel(string logLine)
    {
        return LogLevelPrefixMsg
            .Skip(1)
            .Where(kvp => logLine.StartsWith(kvp.Value))
            .Select(kvp => kvp.Key).FirstOrDefault(LogLevel.Unknown);
    }

    public static string OutputForShortLog(LogLevel logLevel, string message)
    {
        return $"{(int)logLevel}:{message}";
    }
}
