using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using WikiComparison.Tests.Api;
using WikiComparison.Tests.Base;
using WikiComparison.Tests.Pages;
using WikiComparison.Tests.Services;
using WikiComparison.Tests.Utilities;

namespace WikiComparison.Tests.Tests;

[TestFixture]
public class WikiComparisonTests : TestBase
{
    [Test]
    public async Task DebuggingFeatures_Should_Have_Same_UniqueWordCount()
    {
        var logger =
            Services.GetRequiredService<Logger>();

        var apiClient =
            Services.GetRequiredService<MediaWikiClient>();

        var normalizer =
            Services.GetRequiredService<TextNormalizer>();

        var wordCounter =
            Services.GetRequiredService<WordCountService>();

        TestReport =
            Extent.CreateTest(
                "DebuggingFeatures_Should_Have_Same_UniqueWordCount");

        var wikiPage =
            new WikipediaPage(Page);

        logger.Info("Navigating to Wikipedia page");

        await wikiPage.NavigateAsync();

        await wikiPage.VerifyPageLoadedAsync();

        TestReport.Pass(
            "Wikipedia page loaded successfully");

        logger.Info("Opening Debugging Features section");

        await wikiPage.OpenDebuggingFeaturesAsync();

        await wikiPage.VerifyDebuggingFeaturesSectionLoadedAsync();

        TestReport.Pass(
            "Debugging Features section opened");

        logger.Info("Extracting UI text");

        var uiText =
            await wikiPage.GetDebuggingFeaturesTextAsync();

        Assert.That(
            uiText,
            Is.Not.Null.And.Not.Empty,
            "UI returned no text.");

        logger.Info("Extracting API text");

        var apiText =
            await apiClient.GetDebuggingFeaturesTextAsync();

        Assert.That(
            apiText,
            Is.Not.Null.And.Not.Empty,
            "API returned no text.");

        var normalizedUi =
            normalizer.Normalize(uiText);

        var normalizedApi =
            normalizer.Normalize(apiText);

        var uiCount =
            wordCounter.CountUniqueWords(normalizedUi);

        var apiCount =
            wordCounter.CountUniqueWords(normalizedApi);

        logger.Info($"UI Count: {uiCount}");
        logger.Info($"API Count: {apiCount}");

        TestReport.Info($"UI Count: {uiCount}");
        TestReport.Info($"API Count: {apiCount}");

        try
        {
            Assert.That(
                uiCount,
                Is.EqualTo(apiCount),
                "Unique word counts do not match.");

            TestReport.Pass(
                "UI and API unique word counts match");
        }
        catch (Exception ex)
        {
            TestReport.Fail(ex.Message);
            throw;
        }
    }
}