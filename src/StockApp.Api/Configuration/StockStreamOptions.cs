namespace StockApp.Api.Configuration;

public sealed class StockStreamOptions
{
    public const string SectionName = "Streaming";

    public TimeSpan BroadcastInterval { get; set; } = TimeSpan.FromSeconds(3);

    public string[] Symbols { get; set; } = ["MSFT", "AAPL", "GOOGL", "TSLA"];
}

