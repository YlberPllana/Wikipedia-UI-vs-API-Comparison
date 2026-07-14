using HtmlAgilityPack;
using Newtonsoft.Json.Linq;
using WikiComparison.Tests.Utilities;

namespace WikiComparison.Tests.Api;

public class MediaWikiClient
{
    private readonly Logger _logger;
    private readonly HttpClient _httpClient;

    public MediaWikiClient(Logger logger)
    {
        _logger = logger;

        _httpClient = new HttpClient();

        _httpClient.DefaultRequestHeaders.Add(
            "User-Agent",
            "WikiComparisonAssignment/1.0");
    }

    public async Task<string> GetDebuggingFeaturesTextAsync()
    {
        var sectionIndex =
            await GetDebuggingFeaturesSectionIndexAsync();

        var sectionUrl =
            $"https://en.wikipedia.org/w/api.php?action=parse&page=Playwright_(software)&prop=text&section={sectionIndex}&format=json";

        var response =
            await _httpClient.GetStringAsync(sectionUrl);

        var json =
            JObject.Parse(response);

        var html =
            json["parse"]?["text"]?["*"]?.ToString();

        if (string.IsNullOrWhiteSpace(html))
        {
            throw new Exception(
                "Debugging features section content not found.");
        }

        var document =
            new HtmlDocument();

        document.LoadHtml(html);

        var references =
            document.DocumentNode.SelectNodes(
                "//ol[contains(@class,'references')]");

        if (references != null)
        {
            foreach (var reference in references)
            {
                reference.Remove();
            }
        }

        var contentNodes =
            document.DocumentNode.SelectNodes(
                "//p | //li");

        if (contentNodes == null)
        {
            return string.Empty;
        }

        var result =
            string.Join(
                " ",
                contentNodes.Select(node =>
                    HtmlEntity.DeEntitize(
                        node.InnerText)));

        return result.Trim();
    }

    private async Task<string> GetDebuggingFeaturesSectionIndexAsync()
    {
        const string sectionsUrl =
            "https://en.wikipedia.org/w/api.php?action=parse&page=Playwright_(software)&prop=sections&format=json";

        var response =
            await _httpClient.GetStringAsync(sectionsUrl);

        var json =
            JObject.Parse(response);

        var sections =
            json["parse"]?["sections"];

        if (sections == null)
        {
            throw new Exception(
                "No sections returned by API.");
        }

        foreach (var section in sections)
        {
            var title =
                section["line"]?.ToString();

            if (string.Equals(
                title,
                "Debugging features",
                StringComparison.OrdinalIgnoreCase))
            {
                return section["index"]!.ToString();
            }
        }

        throw new Exception(
            "Debugging features section not found.");
    }
}