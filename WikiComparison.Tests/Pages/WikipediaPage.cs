using Microsoft.Playwright;
using NUnit.Framework;

namespace WikiComparison.Tests.Pages;

public class WikipediaPage(IPage page)
{
    private readonly IPage _page = page;

    private ILocator Heading =>
        _page.Locator("#firstHeading");

    private ILocator DebuggingFeaturesLink =>
        _page.Locator("#toc-Debugging_features");

    private ILocator DebuggingFeaturesHeading =>
        _page.Locator("#Debugging_features");

    public async Task NavigateAsync()
    {
        await _page.GotoAsync(
            "https://en.wikipedia.org/wiki/Playwright_(software)");
    }

    public async Task VerifyPageLoadedAsync()
    {
        await Assertions.Expect(Heading)
            .ToHaveTextAsync("Playwright (software)");

        Assert.That(
            _page.Url,
            Does.Contain("Playwright_(software)"));
    }

    public async Task OpenDebuggingFeaturesAsync()
    {
        await Assertions.Expect(
            DebuggingFeaturesLink)
            .ToBeVisibleAsync();

        await DebuggingFeaturesLink.ClickAsync();

        await _page.WaitForURLAsync(
            "**#Debugging_features");

        Assert.That(
            _page.Url,
            Does.Contain("#Debugging_features"));
    }

    public async Task VerifyDebuggingFeaturesSectionLoadedAsync()
    {
        await Assertions.Expect(
            DebuggingFeaturesHeading)
            .ToBeVisibleAsync();

        await Assertions.Expect(
            DebuggingFeaturesHeading)
            .ToHaveTextAsync("Debugging features");
    }

    public async Task<string> GetDebuggingFeaturesTextAsync()
    {
        return await _page.EvaluateAsync<string>(
        @"() => {

            const heading =
                document.getElementById('Debugging_features');

            if (!heading)
                return '';

            const section =
                heading.closest('section');

            if (!section)
                return '';

            let result = '';

            const elements =
                section.querySelectorAll('p, li');

            elements.forEach(element => {
                result += ' ' + element.innerText;
            });

            return result.trim();
        }");
    }
}