using Microsoft.EntityFrameworkCore;
using StockApp.Application.Abstractions;
using StockApp.Domain.Models;

namespace StockApp.Infrastructure.Persistence;

public sealed class StockQuoteRepository : IStockQuoteRepository
{
    private readonly StockDbContext _dbContext;

    public StockQuoteRepository(StockDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<StockQuote?> GetLatestAsync(string symbol, CancellationToken cancellationToken = default)
    {
        var snapshot = await _dbContext.StockQuotes
            .AsNoTracking()
            .FirstOrDefaultAsync(q => q.Symbol == symbol, cancellationToken);

        return snapshot?.ToDomain();
    }

    public async Task SaveAsync(StockQuote quote, CancellationToken cancellationToken = default)
    {
        var snapshot = await _dbContext.StockQuotes
            .FirstOrDefaultAsync(x => x.Symbol == quote.Symbol, cancellationToken);

        if (snapshot is null)
        {
            snapshot = quote.ToSnapshot();
            await _dbContext.StockQuotes.AddAsync(snapshot, cancellationToken);
        }
        else
        {
            snapshot.UpdateFromDomain(quote);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}

internal static class StockQuoteSnapshotMapping
{
    public static StockQuoteSnapshot ToSnapshot(this StockQuote quote)
        => new()
        {
            Symbol = quote.Symbol,
            CompanyName = quote.CompanyName,
            Price = quote.Price,
            Change = quote.Change,
            ChangePercent = quote.ChangePercent,
            Open = quote.Open,
            High = quote.High,
            Low = quote.Low,
            PreviousClose = quote.PreviousClose,
            LastUpdatedUtc = quote.LastUpdatedUtc
        };

    public static void UpdateFromDomain(this StockQuoteSnapshot snapshot, StockQuote quote)
    {
        snapshot.CompanyName = quote.CompanyName;
        snapshot.Price = quote.Price;
        snapshot.Change = quote.Change;
        snapshot.ChangePercent = quote.ChangePercent;
        snapshot.Open = quote.Open;
        snapshot.High = quote.High;
        snapshot.Low = quote.Low;
        snapshot.PreviousClose = quote.PreviousClose;
        snapshot.LastUpdatedUtc = quote.LastUpdatedUtc;
    }

    public static StockQuote ToDomain(this StockQuoteSnapshot snapshot)
        => new(
            snapshot.Symbol,
            snapshot.CompanyName,
            snapshot.Price,
            snapshot.Change,
            snapshot.ChangePercent,
            snapshot.Open,
            snapshot.High,
            snapshot.Low,
            snapshot.PreviousClose,
            snapshot.LastUpdatedUtc);
}

