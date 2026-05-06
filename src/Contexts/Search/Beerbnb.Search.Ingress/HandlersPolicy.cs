namespace Beerbnb.Search.Ingress;

internal static class HandlersPolicy
{
    internal static string MapCancellationPolicy(int policy) => policy switch
    {
        0 => "Flexible",
        1 => "Moderate",
        2 => "Strict",
        3 => "NonRefundable",
        _ => "Unknown"
    };
}
