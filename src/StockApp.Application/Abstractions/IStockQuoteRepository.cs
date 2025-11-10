using StockApp.Domain.Models;

namespace StockApp.Application.Abstractions;

/// <summary>
/// Persists the most recent quote information for a ticker.
/// </summary>
public interface IStockQuoteRepository
{
    Task<StockQuote?> GetLatestAsync(string symbol, CancellationToken cancellationToken = default);

    Task SaveAsync(StockQuote quote, CancellationToken cancellationToken = default);
}

