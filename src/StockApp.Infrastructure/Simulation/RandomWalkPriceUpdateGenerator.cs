using StockApp.Application.Abstractions;
using StockApp.Domain.Models;

namespace StockApp.Infrastructure.Simulation;

public sealed class RandomWalkPriceUpdateGenerator : IStockPriceUpdateGenerator
{
    private const decimal MaxStepPercent = 1.5m;

    public StockQuote GenerateNext(StockQuote currentQuote)
    {
        var baseline = currentQuote.Price <= 0 ? 1m : currentQuote.Price;
        var stepPercent = NextPercentDelta();

        var nextPrice = decimal.Round(Math.Max(0.01m, baseline * (1 + stepPercent)), 2, MidpointRounding.AwayFromZero);
        var change = decimal.Round(nextPrice - baseline, 2, MidpointRounding.AwayFromZero);
        var changePercent = baseline == 0 ? 0 : decimal.Round((change / baseline) * 100, 2, MidpointRounding.AwayFromZero);

        var high = Math.Max(currentQuote.High, nextPrice);
        var low = currentQuote.Low <= 0 ? nextPrice : Math.Min(currentQuote.Low, nextPrice);

        return currentQuote with
        {
            Price = nextPrice,
            Change = change,
            ChangePercent = changePercent,
            PreviousClose = baseline,
            High = high,
            Low = low,
            LastUpdatedUtc = DateTimeOffset.UtcNow
        };
    }

    private static decimal NextPercentDelta()
    {
        var value = (decimal)(Random.Shared.NextDouble() * 2 - 1); // [-1, 1)
        return value * (MaxStepPercent / 100m);
    }
}

