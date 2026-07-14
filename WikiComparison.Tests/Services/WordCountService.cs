namespace WikiComparison.Tests.Services;

public class WordCountService
{
    public int CountUniqueWords(string text)
    {
        return text
            .Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries)
            .Distinct()
            .Count();
    }
}