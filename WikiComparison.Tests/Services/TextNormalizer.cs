using System.Text.RegularExpressions;

namespace WikiComparison.Tests.Services;

public class TextNormalizer
{
    public string Normalize(string text)
    {
        // Remove citation markers like [1], [15]
        text = Regex.Replace(
            text,
            @"\[\d+\]",
            "");

        // Remove reference entries starting with ^
        text = Regex.Replace(
            text,
            @"\^\s.*",
            "",
            RegexOptions.Singleline);

        text = text.ToLowerInvariant();

        text = Regex.Replace(
            text,
            @"[^\w\s]",
            "");

        text = Regex.Replace(
            text,
            @"\s+",
            " ");

        return text.Trim();
    }
}