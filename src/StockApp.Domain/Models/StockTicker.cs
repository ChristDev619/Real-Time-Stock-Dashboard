namespace StockApp.Domain.Models;

/// <summary>
/// Value object describing a stock symbol and optional display metadata.
/// </summary>
public sealed record StockTicker(
    string Symbol,
    string CompanyName);

