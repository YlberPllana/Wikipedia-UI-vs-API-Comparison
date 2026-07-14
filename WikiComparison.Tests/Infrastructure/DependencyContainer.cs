using Microsoft.Extensions.DependencyInjection;
using WikiComparison.Tests.Api;
using WikiComparison.Tests.Services;
using WikiComparison.Tests.Utilities;

namespace WikiComparison.Tests.Infrastructure;

public static class DependencyContainer
{
    public static ServiceProvider Build()
    {
        var services = new ServiceCollection();

        services.AddSingleton<Logger>();

        services.AddTransient<MediaWikiClient>();

        services.AddTransient<TextNormalizer>();

        services.AddTransient<WordCountService>();

        return services.BuildServiceProvider();
    }
}