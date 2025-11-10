using Microsoft.Extensions.Logging;
using StockApp.Application.Abstractions;
using StockApp.Domain.Models;

namespace StockApp.Application.Services;

public sealed class StockStreamingService : IStockStreamingService
{
    private readonly IStockQuoteRepository _repository;
    private readonly IStockQuoteService _quoteService;
    private readonly IStockUpdateBroadcaster _broadcaster;
    private readonly IStockPriceUpdateGenerator _updateGenerator;
    private readonly ILogger<StockStreamingService> _logger;

    public StockStreamingService(
        IStockQuoteRepository repository,
        IStockQuoteService quoteService,
        IStockUpdateBroadcaster broadcaster,
        IStockPriceUpdateGenerator updateGenerator,
        ILogger<StockStreamingService> logger)
    {
        _repository = repository;
        _quoteService = quoteService;
        _broadcaster = broadcaster;
        _updateGenerator = updateGenerator;
        _logger = logger;
    }

    public async Task StreamSnapshotAsync(string symbol, CancellationToken cancellationToken = default)
    {
        var quote = await _quoteService.GetOrFetchAsync(symbol, cancellationToken);
        await _broadcaster.BroadcastSnapshotAsync(quote, cancellationToken);
    }

    public async Task StreamSimulatedUpdateAsync(string symbol, CancellationToken cancellationToken = default)
    {
        var current = await _repository.GetLatestAsync(symbol, cancellationToken)
                      ?? await _quoteService.RefreshAsync(symbol, cancellationToken);

        var next = _updateGenerator.GenerateNext(current);
        await _repository.SaveAsync(next, cancellationToken);

        var update = new StockPriceUpdate(
            next.Symbol,
            next.Price,
            next.Change,
            next.ChangePercent,
            next.LastUpdatedUtc);

        _logger.LogDebug("Broadcasting simulated update for {Symbol} at {Timestamp}", next.Symbol, next.LastUpdatedUtc);

        await _broadcaster.BroadcastUpdateAsync(update, cancellationToken);
    }
}

