namespace StockApp.Application.Options;

/// <summary>
/// Controls how the application fetches and caches quotes.
/// </summary>
public sealed class StockQuoteOptions
{
    /// <summary>
    /// Maximum age for a cached quote before fetching from the provider.
    /// </summary>
    public TimeSpan MaxCacheAge { get; set; } = TimeSpan.FromMinutes(1);
}

