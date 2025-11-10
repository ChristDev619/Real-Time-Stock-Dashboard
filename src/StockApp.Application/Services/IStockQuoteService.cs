using StockApp.Domain.Models;

namespace StockApp.Application.Services;

public interface IStockQuoteService
{
    Task<StockQuote> GetOrFetchAsync(string symbol, CancellationToken cancellationToken = default);

    Task<StockQuote> RefreshAsync(string symbol, CancellationToken cancellationToken = default);
}

