namespace StockApp.Domain.Models;

/// <summary>
/// Represents the latest known quote for a stock ticker.
/// </summary>
public sealed record StockQuote(
    string Symbol,
    string CompanyName,
    decimal Price,
    decimal Change,
    decimal ChangePercent,
    decimal Open,
    decimal High,
    decimal Low,
    decimal PreviousClose,
    DateTimeOffset LastUpdatedUtc);

