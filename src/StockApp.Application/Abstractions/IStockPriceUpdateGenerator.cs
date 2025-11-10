using StockApp.Domain.Models;

namespace StockApp.Application.Abstractions;

/// <summary>
/// Produces simulated price movements used for demos or backtesting.
/// </summary>
public interface IStockPriceUpdateGenerator
{
    StockQuote GenerateNext(StockQuote currentQuote);
}

