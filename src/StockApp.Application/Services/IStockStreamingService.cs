namespace StockApp.Application.Services;

public interface IStockStreamingService
{
    Task StreamSnapshotAsync(string symbol, CancellationToken cancellationToken = default);

    Task StreamSimulatedUpdateAsync(string symbol, CancellationToken cancellationToken = default);
}

