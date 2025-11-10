using Microsoft.Extensions.DependencyInjection;
using StockApp.Application.Services;

namespace StockApp.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IStockQuoteService, StockQuoteService>();
        services.AddScoped<IStockStreamingService, StockStreamingService>();

        return services;
    }
}

