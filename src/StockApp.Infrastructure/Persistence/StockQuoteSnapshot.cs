using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StockApp.Infrastructure.Persistence;

[Table("stock_quotes")]
public sealed class StockQuoteSnapshot
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [Column("symbol")]
    [MaxLength(16)]
    public string Symbol { get; set; } = string.Empty;

    [Required]
    [Column("company_name")]
    [MaxLength(256)]
    public string CompanyName { get; set; } = string.Empty;

    [Column("price")]
    public decimal Price { get; set; }

    [Column("change")]
    public decimal Change { get; set; }

    [Column("change_percent")]
    public decimal ChangePercent { get; set; }

    [Column("open")]
    public decimal Open { get; set; }

    [Column("high")]
    public decimal High { get; set; }

    [Column("low")]
    public decimal Low { get; set; }

    [Column("previous_close")]
    public decimal PreviousClose { get; set; }

    [Column("last_updated_utc")]
    public DateTimeOffset LastUpdatedUtc { get; set; }
}

