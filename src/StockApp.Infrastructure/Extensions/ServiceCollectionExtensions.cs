using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StockApp.Application.Abstractions;
using StockApp.Application.Options;
using StockApp.Infrastructure.Configuration;
using StockApp.Infrastructure.External;
using StockApp.Infrastructure.Persistence;
using StockApp.Infrastructure.RealTime;
using StockApp.Infrastructure.Simulation;

namespace StockApp.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<AlphaVantageOptions>(configuration.GetSection(AlphaVantageOptions.SectionName));
        services.Configure<StockQuoteOptions>(configuration.GetSection("StockQuotes"));

        services.AddDbContext<StockDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString("StockDatabase")
                                   ?? throw new InvalidOperationException("Connection string 'StockDatabase' is missing.");

            connectionString = Environment.ExpandEnvironmentVariables(connectionString);

            options.UseNpgsql(connectionString);
        });

        services.AddHttpClient<AlphaVantageQuoteProvider>((sp, client) =>
        {
            var options = sp.GetRequiredService<Microsoft.Extensions.Options.IOptionsMonitor<AlphaVantageOptions>>().CurrentValue;
            client.BaseAddress = new Uri(options.BaseUrl);
            client.Timeout = options.Timeout;
        });

        services.AddScoped<IQuoteProvider, AlphaVantageQuoteProvider>();
        services.AddScoped<IStockQuoteRepository, StockQuoteRepository>();
        services.AddSingleton<IStockPriceUpdateGenerator, RandomWalkPriceUpdateGenerator>();
        services.AddScoped<IStockUpdateBroadcaster, SignalRStockUpdateBroadcaster>();

        return services;
    }
}

