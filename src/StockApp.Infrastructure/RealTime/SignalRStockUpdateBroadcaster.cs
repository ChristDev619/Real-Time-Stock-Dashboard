using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using StockApp.Application.Abstractions;
using StockApp.Domain.Models;

namespace StockApp.Infrastructure.RealTime;

public sealed class SignalRStockUpdateBroadcaster : IStockUpdateBroadcaster
{
    private readonly IHubContext<StocksHub> _hubContext;
    private readonly ILogger<SignalRStockUpdateBroadcaster> _logger;

    public SignalRStockUpdateBroadcaster(
        IHubContext<StocksHub> hubContext,
        ILogger<SignalRStockUpdateBroadcaster> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    public Task BroadcastSnapshotAsync(StockQuote quote, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Sending snapshot for {Symbol}", quote.Symbol);
        return _hubContext.Clients
            .Group(StocksHub.GetGroupName(quote.Symbol))
            .SendAsync("ReceiveSnapshot", quote, cancellationToken: cancellationToken);
    }

    public Task BroadcastUpdateAsync(StockPriceUpdate update, CancellationToken cancellationToken = default)
    {
        _logger.LogTrace("Sending update for {Symbol} at {Timestamp}", update.Symbol, update.TimestampUtc);
        return _hubContext.Clients
            .Group(StocksHub.GetGroupName(update.Symbol))
            .SendAsync("ReceiveUpdate", update, cancellationToken: cancellationToken);
    }
}

