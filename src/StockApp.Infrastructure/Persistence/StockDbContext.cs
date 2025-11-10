using Microsoft.EntityFrameworkCore;

namespace StockApp.Infrastructure.Persistence;

public sealed class StockDbContext(DbContextOptions<StockDbContext> options) : DbContext(options)
{
    public DbSet<StockQuoteSnapshot> StockQuotes => Set<StockQuoteSnapshot>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<StockQuoteSnapshot>()
            .HasIndex(x => x.Symbol)
            .IsUnique();
    }
}

