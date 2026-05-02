namespace Beerbnb.Api.Extensions;

internal static class ConfigurationExtensions
{
    internal static void AddContexts(this IConfigurationBuilder configurationBuilder, string[] contexts)
    {
        foreach (string context in contexts)
        {
            configurationBuilder.AddJsonFile($"ContextConfigs/context.{context}.json", false, true);
            configurationBuilder.AddJsonFile($"ContextConfigs/context.{context}.Development.json", true, true);
        }
    }
}
