using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StockApp.Api.Configuration;
using StockApp.Application.Services;

namespace StockApp.Api.HostedServices;

public sealed class PriceUpdateWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<PriceUpdateWorker> _logger;
    private readonly StockStreamOptions _options;

    public PriceUpdateWorker(
        IServiceProvider serviceProvider,
        IOptions<StockStreamOptions> options,
        ILogger<PriceUpdateWorker> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _options = options.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Price update worker started with interval {Interval}", _options.BroadcastInterval);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await DispatchUpdatesAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                // ignore cancellation
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while dispatching price updates.");
            }

            await Task.Delay(_options.BroadcastInterval, stoppingToken);
        }
    }

    private async Task DispatchUpdatesAsync(CancellationToken cancellationToken)
    {
        if (_options.Symbols.Length == 0)
        {
            _logger.LogWarning("No symbols configured for streaming updates.");
            return;
        }

        using var scope = _serviceProvider.CreateScope();
        var streamingService = scope.ServiceProvider.GetRequiredService<IStockStreamingService>();

        foreach (var symbol in _options.Symbols)
        {
            try
            {
                await streamingService.StreamSimulatedUpdateAsync(symbol, cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Failed to stream update for {Symbol}", symbol);
            }
        }
    }
}

