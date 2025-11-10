using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StockApp.Application.Abstractions;
using StockApp.Application.Options;
using StockApp.Domain.Models;

namespace StockApp.Application.Services;

public sealed class StockQuoteService : IStockQuoteService
{
    private readonly IQuoteProvider _quoteProvider;
    private readonly IStockQuoteRepository _repository;
    private readonly ILogger<StockQuoteService> _logger;
    private readonly StockQuoteOptions _options;

    public StockQuoteService(
        IQuoteProvider quoteProvider,
        IStockQuoteRepository repository,
        IOptions<StockQuoteOptions> options,
        ILogger<StockQuoteService> logger)
    {
        _quoteProvider = quoteProvider;
        _repository = repository;
        _logger = logger;
        _options = options.Value;
    }

    public async Task<StockQuote> GetOrFetchAsync(string symbol, CancellationToken cancellationToken = default)
    {
        var normalizedSymbol = NormalizeSymbol(symbol);

        var cached = await _repository.GetLatestAsync(normalizedSymbol, cancellationToken);
        if (cached is { } quote && !IsStale(quote))
        {
            _logger.LogDebug("Serving cached quote for {Symbol}", normalizedSymbol);
            return quote;
        }

        return await RefreshAsync(normalizedSymbol, cancellationToken);
    }

    public async Task<StockQuote> RefreshAsync(string symbol, CancellationToken cancellationToken = default)
    {
        var normalizedSymbol = NormalizeSymbol(symbol);
        _logger.LogInformation("Fetching fresh quote for {Symbol}", normalizedSymbol);

        var freshQuote = await _quoteProvider.FetchQuoteAsync(normalizedSymbol, cancellationToken);
        await _repository.SaveAsync(freshQuote, cancellationToken);

        return freshQuote;
    }

    private static string NormalizeSymbol(string symbol)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(symbol);
        return symbol.Trim().ToUpperInvariant();
    }

    private bool IsStale(StockQuote quote)
        => DateTimeOffset.UtcNow - quote.LastUpdatedUtc > _options.MaxCacheAge;
}

