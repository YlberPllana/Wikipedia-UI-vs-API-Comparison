using NUnit.Framework;

namespace WikiComparison.Tests.Utilities;

public class Logger
{
    private static readonly string LogsFolder =
        Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "Logs");

    private static readonly string LogFile =
        Path.Combine(
            LogsFolder,
            $"TestExecution_{DateTime.Now:yyyyMMdd_HHmmss}.log");

    private static bool _initialized;

    public Logger()
    {
        if (_initialized)
        {
            return;
        }

        Directory.CreateDirectory(LogsFolder);

        File.WriteAllText(
            LogFile,
            $"=== Test Run Started: {DateTime.Now:yyyy-MM-dd HH:mm:ss} ==={Environment.NewLine}{Environment.NewLine}");

        _initialized = true;
    }

    public void Info(string message)
    {
        WriteLog("INFO", message);
    }

    public void Error(string message)
    {
        WriteLog("ERROR", message);
    }

    private static void WriteLog(
        string level,
        string message)
    {
        var logMessage =
            $"[{DateTime.Now:HH:mm:ss}] {level}: {message}";

        TestContext.Progress.WriteLine(logMessage);

        File.AppendAllText(
            LogFile,
            logMessage + Environment.NewLine);
    }
}