using AventStack.ExtentReports;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using NUnit.Framework.Interfaces;
using WikiComparison.Tests.Infrastructure;
using WikiComparison.Tests.Reports;

namespace WikiComparison.Tests.Base;

public class TestBase
{
    protected IPlaywright Playwright = null!;
    protected IBrowser Browser = null!;
    protected IPage Page = null!;

    protected ExtentReports Extent = null!;
    protected ExtentTest TestReport = null!;

    protected ServiceProvider Services = null!;

    [SetUp]
    public async Task Setup()
    {
        Services =
            DependencyContainer.Build();

        Playwright =
            await Microsoft.Playwright.Playwright.CreateAsync();

        Browser =
            await Playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = false
                });

        Page =
            await Browser.NewPageAsync();

        Extent =
            ExtentReportManager.GetInstance();
    }

    [TearDown]
    public async Task TearDown()
    {
        try
        {
            var reportsFolder =
                Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Reports");

            Directory.CreateDirectory(reportsFolder);

            var timestamp =
                DateTime.Now.ToString("yyyyMMdd_HHmmss");

            var status =
                TestContext.CurrentContext.Result.Outcome.Status;

            var screenshotName =
                $"{TestContext.CurrentContext.Test.Name}_{status}_{timestamp}.png";

            var screenshotPath =
                Path.Combine(
                    reportsFolder,
                    screenshotName);

            await Page.ScreenshotAsync(
                new PageScreenshotOptions
                {
                    Path = screenshotPath,
                    FullPage = true
                });
        }
        catch
        {
        }

        await Browser.CloseAsync();

        Playwright.Dispose();

        Extent.Flush();

        Services.Dispose();
    }
}