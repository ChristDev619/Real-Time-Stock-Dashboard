namespace StockApp.Domain.Models;

/// <summary>
/// Represents an incremental price change emitted to clients.
/// </summary>
public sealed record StockPriceUpdate(
    string Symbol,
    decimal Price,
    decimal Change,
    decimal ChangePercent,
    DateTimeOffset TimestampUtc);

