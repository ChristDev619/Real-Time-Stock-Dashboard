using StockApp.Domain.Models;

namespace StockApp.Application.Abstractions;

/// <summary>
/// Retrieves authoritative quotes from an external market data source.
/// </summary>
public interface IQuoteProvider
{
    Task<StockQuote> FetchQuoteAsync(string symbol, CancellationToken cancellationToken = default);
}

