using Microsoft.AspNetCore.SignalR;

namespace StockApp.Infrastructure.RealTime;

public sealed class StocksHub : Hub
{
    internal const string SymbolGroupPrefix = "symbol:";

    public async Task Subscribe(string symbol)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(symbol);
        await Groups.AddToGroupAsync(Context.ConnectionId, GetGroupName(symbol));
    }

    public async Task Unsubscribe(string symbol)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(symbol);
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, GetGroupName(symbol));
    }

    internal static string GetGroupName(string symbol)
        => $"{SymbolGroupPrefix}{symbol.Trim().ToUpperInvariant()}";
}

