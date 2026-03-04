using System;

class Program
{
    static void Main()
    {
        Sharpfy.Run("console_logger_write", () =>
        {
            var logger = new ConsoleLogger();
            logger.Write("hello");

            Sharpfy.AssertEq(logger.Messages.Count, 1, "one message written");
            Sharpfy.AssertEq(logger.Messages[0], "hello", "message content is hello");
        });

        Sharpfy.Run("console_logger_log_formats", () =>
        {
            var logger = new ConsoleLogger();
            logger.Log(LogLevel.Info, "started");

            Sharpfy.AssertEq(logger.Messages.Count, 1, "one message logged");
            Sharpfy.AssertEq(logger.Messages[0], "[Info] started", "log formats with level prefix");
        });

        Sharpfy.Run("console_logger_multiple_levels", () =>
        {
            var logger = new ConsoleLogger();
            logger.Log(LogLevel.Info, "a");
            logger.Log(LogLevel.Warning, "b");
            logger.Log(LogLevel.Error, "c");

            Sharpfy.AssertEq(logger.Messages.Count, 3, "three messages logged");
            Sharpfy.AssertEq(logger.Messages[0], "[Info] a", "info message");
            Sharpfy.AssertEq(logger.Messages[1], "[Warning] b", "warning message");
            Sharpfy.AssertEq(logger.Messages[2], "[Error] c", "error message");
        });

        Sharpfy.Run("filtered_logger_passes_above_min", () =>
        {
            var inner = new ConsoleLogger();
            var filtered = new FilteredLogger(LogLevel.Warning, inner);
            filtered.Log(LogLevel.Warning, "warn");
            filtered.Log(LogLevel.Error, "err");

            Sharpfy.AssertEq(filtered.Messages.Count, 2, "two messages passed filter");
            Sharpfy.AssertEq(filtered.Messages[0], "[Warning] warn", "warning passed");
            Sharpfy.AssertEq(filtered.Messages[1], "[Error] err", "error passed");
        });

        Sharpfy.Run("filtered_logger_blocks_below_min", () =>
        {
            var inner = new ConsoleLogger();
            var filtered = new FilteredLogger(LogLevel.Error, inner);
            filtered.Log(LogLevel.Info, "info");
            filtered.Log(LogLevel.Warning, "warn");

            Sharpfy.AssertEq(filtered.Messages.Count, 0, "no messages passed filter");
        });

        Sharpfy.Run("filtered_logger_error_only", () =>
        {
            var inner = new ConsoleLogger();
            var filtered = new FilteredLogger(LogLevel.Error, inner);
            filtered.Log(LogLevel.Info, "a");
            filtered.Log(LogLevel.Warning, "b");
            filtered.Log(LogLevel.Error, "c");

            Sharpfy.AssertEq(filtered.Messages.Count, 1, "only error passed");
            Sharpfy.AssertEq(filtered.Messages[0], "[Error] c", "error message content");
        });

        Sharpfy.Run("filtered_logger_info_passes_all", () =>
        {
            var inner = new ConsoleLogger();
            var filtered = new FilteredLogger(LogLevel.Info, inner);
            filtered.Log(LogLevel.Info, "a");
            filtered.Log(LogLevel.Warning, "b");
            filtered.Log(LogLevel.Error, "c");

            Sharpfy.AssertEq(filtered.Messages.Count, 3, "all messages pass with Info min level");
        });

        Sharpfy.Run("filtered_logger_stores_properties", () =>
        {
            var inner = new ConsoleLogger();
            var filtered = new FilteredLogger(LogLevel.Warning, inner);

            Sharpfy.AssertEq(filtered.MinLevel, LogLevel.Warning, "min level is Warning");
            Sharpfy.AssertEq(filtered.Inner, inner, "inner logger is stored");
        });

        Sharpfy.Report();
    }
}
