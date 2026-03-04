using System;
using System.Collections.Generic;

public enum LogLevel
{
    Info,
    Warning,
    Error
}

public abstract class Logger
{
    // TODO: Write the message to the output.
    public abstract void Write(string message);

    // TODO: Format as "[{level}] {message}" and call Write.
    public virtual void Log(LogLevel level, string message)
    {
        throw new NotImplementedException();
    }
}

public class ConsoleLogger : Logger
{
    public List<string> Messages { get; } = new List<string>();

    // TODO: Append message to Messages list.
    public override void Write(string message)
    {
        throw new NotImplementedException();
    }
}

public class FilteredLogger : Logger
{
    public LogLevel MinLevel { get; }
    public Logger Inner { get; }
    public List<string> Messages { get; } = new List<string>();

    // TODO: Initialize with minimum log level and inner logger.
    public FilteredLogger(LogLevel minLevel, Logger inner)
    {
        throw new NotImplementedException();
    }

    // TODO: Append message to Messages list.
    public override void Write(string message)
    {
        throw new NotImplementedException();
    }

    // TODO: Only call base.Log if level >= MinLevel.
    public override void Log(LogLevel level, string message)
    {
        throw new NotImplementedException();
    }
}
