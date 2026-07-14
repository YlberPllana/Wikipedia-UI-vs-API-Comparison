using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace WikiComparison.Tests.Reports;

public static class ExtentReportManager
{
    private static ExtentReports? _extent;

    public static ExtentReports GetInstance()
    {
        if (_extent != null)
        {
            return _extent;
        }

        var reportsFolder =
            Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Reports");

        Directory.CreateDirectory(reportsFolder);

        var htmlReporter =
            new ExtentSparkReporter(
                Path.Combine(
                    reportsFolder,
                    $"ExtentReport_{DateTime.Now:yyyyMMdd_HHmmss}.html"));

        _extent = new ExtentReports();

        _extent.AttachReporter(htmlReporter);

        return _extent;
    }
}