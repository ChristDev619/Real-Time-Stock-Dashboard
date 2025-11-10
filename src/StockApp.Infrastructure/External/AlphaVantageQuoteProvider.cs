using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StockApp.Application.Abstractions;
using StockApp.Domain.Models;
using StockApp.Infrastructure.Configuration;

namespace StockApp.Infrastructure.External;

public sealed class AlphaVantageQuoteProvider : IQuoteProvider
{
    private readonly HttpClient _httpClient;
    private readonly IOptionsMonitor<AlphaVantageOptions> _options;
    private readonly ILogger<AlphaVantageQuoteProvider> _logger;

    public AlphaVantageQuoteProvider(
        HttpClient httpClient,
        IOptionsMonitor<AlphaVantageOptions> options,
        ILogger<AlphaVantageQuoteProvider> logger)
    {
        _httpClient = httpClient;
        _options = options;
        _logger = logger;
    }

    public async Task<StockQuote> FetchQuoteAsync(string symbol, CancellationToken cancellationToken = default)
    {
        var options = _options.CurrentValue;

        if (string.IsNullOrWhiteSpace(options.ApiKey))
        {
            throw new InvalidOperationException("Alpha Vantage API key is not configured.");
        }

        var requestUri = new UriBuilder(options.BaseUrl)
        {
            Path = "query",
            Query = $"function=GLOBAL_QUOTE&symbol={Uri.EscapeDataString(symbol)}&apikey={options.ApiKey}"
        }.Uri;

        using var response = await _httpClient.GetAsync(requestUri, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogError("Alpha Vantage responded with {StatusCode}: {Body}", response.StatusCode, body);
            response.EnsureSuccessStatusCode();
        }

        var envelope = await response.Content.ReadFromJsonAsync<GlobalQuoteEnvelope>(cancellationToken: cancellationToken)
                       ?? throw new InvalidOperationException("Unable to deserialize Alpha Vantage response.");

        if (envelope.Quote is null || string.IsNullOrWhiteSpace(envelope.Quote.Symbol))
        {
            var raw = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogError("Alpha Vantage returned an empty payload for {Symbol}. Response: {Body}", symbol, raw);
            throw new InvalidOperationException("Alpha Vantage returned an empty quote payload.");
        }

        return ToDomain(envelope.Quote);
    }

    private static StockQuote ToDomain(GlobalQuote quote)
    {
        var price = ParseDecimal(quote.Price);
        var open = ParseDecimal(quote.Open);
        var high = ParseDecimal(quote.High);
        var low = ParseDecimal(quote.Low);
        var previousClose = ParseDecimal(quote.PreviousClose);
        var change = ParseDecimal(quote.Change);
        var changePercent = ParsePercent(quote.ChangePercent);

        var lastUpdated = DateTimeOffset.UtcNow;

        return new StockQuote(
            quote.Symbol.ToUpperInvariant(),
            quote.Symbol.ToUpperInvariant(),
            price,
            change,
            changePercent,
            open,
            high,
            low,
            previousClose,
            lastUpdated);
    }

    private static decimal ParseDecimal(string input)
        => decimal.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
            ? value
            : 0m;

    private static decimal ParsePercent(string input)
    {
        var trimmed = input?.Trim().TrimEnd('%') ?? "0";
        return ParseDecimal(trimmed);
    }

    private sealed class GlobalQuoteEnvelope
    {
        [JsonPropertyName("Global Quote")]
        public GlobalQuote? Quote { get; init; }
    }

    private sealed class GlobalQuote
    {
        [JsonPropertyName("01. symbol")]
        public string Symbol { get; init; } = string.Empty;

        [JsonPropertyName("02. open")]
        public string Open { get; init; } = "0";

        [JsonPropertyName("03. high")]
        public string High { get; init; } = "0";

        [JsonPropertyName("04. low")]
        public string Low { get; init; } = "0";

        [JsonPropertyName("05. price")]
        public string Price { get; init; } = "0";

        [JsonPropertyName("08. previous close")]
        public string PreviousClose { get; init; } = "0";

        [JsonPropertyName("09. change")]
        public string Change { get; init; } = "0";

        [JsonPropertyName("10. change percent")]
        public string ChangePercent { get; init; } = "0";
    }
}

