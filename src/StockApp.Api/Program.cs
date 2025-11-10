using System.Linq;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using StockApp.Api.Configuration;
using StockApp.Api.HostedServices;
using StockApp.Application.Extensions;
using StockApp.Application.Services;
using StockApp.Infrastructure.Extensions;
using StockApp.Infrastructure.RealTime;
using StockApp.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(["application/octet-stream"]);
});

builder.Services.Configure<StockStreamOptions>(builder.Configuration.GetSection(StockStreamOptions.SectionName));
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddSignalR();
builder.Services.AddHostedService<PriceUpdateWorker>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<StockDbContext>();
    await dbContext.Database.MigrateAsync();
}

app.UseResponseCompression();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/stocks/{symbol}", async (string symbol, IStockQuoteService service, CancellationToken cancellationToken) =>
{
    var quote = await service.GetOrFetchAsync(symbol, cancellationToken);
    return Results.Ok(quote);
});

app.MapPost("/api/stocks/{symbol}/refresh", async (string symbol, IStockQuoteService service, CancellationToken cancellationToken) =>
{
    var quote = await service.RefreshAsync(symbol, cancellationToken);
    return Results.Ok(quote);
});

app.MapGet("/api/config", (IOptions<StockStreamOptions> options) =>
{
    var config = new
    {
        symbols = options.Value.Symbols,
        intervalSeconds = options.Value.BroadcastInterval.TotalSeconds
    };

    return Results.Ok(config);
});

app.MapHub<StocksHub>("/hubs/stocks");
app.MapFallbackToFile("index.html");

app.Run();
