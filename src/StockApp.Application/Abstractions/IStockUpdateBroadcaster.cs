using StockApp.Domain.Models;

namespace StockApp.Application.Abstractions;

/// <summary>
/// Publishes quote snapshots and delta updates to connected clients.
/// </summary>
public interface IStockUpdateBroadcaster
{
    Task BroadcastSnapshotAsync(StockQuote quote, CancellationToken cancellationToken = default);

    Task BroadcastUpdateAsync(StockPriceUpdate update, CancellationToken cancellationToken = default);
}

