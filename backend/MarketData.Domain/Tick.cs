using System.ComponentModel.DataAnnotations;

namespace MarketData.Domain;

/// <summary>
/// Represents a single market data tick containing price and volume information for a financial instrument.
/// </summary>
/// <param name="Symbol">The financial instrument symbol (e.g., "AAPL", "MSFT")</param>
/// <param name="Price">The price of the instrument at the time of the tick</param>
/// <param name="Volume">The volume traded at this price point</param>
/// <param name="Timestamp">The UTC timestamp when this tick was generated</param>
public record Tick(
    [Required, StringLength(10, MinimumLength = 1)] string Symbol,
    [Range(0.01, double.MaxValue)] decimal Price,
    [Range(1, int.MaxValue)] decimal Volume,
    DateTime Timestamp
)
{
    /// <summary>
    /// Creates a new Tick with the current UTC timestamp.
    /// </summary>
    public static Tick Create(string symbol, decimal price, decimal volume)
        => new(symbol, price, volume, DateTime.UtcNow);

    /// <summary>
    /// Validates that the tick data is within acceptable ranges.
    /// </summary>
    public bool IsValid()
        => !string.IsNullOrWhiteSpace(Symbol) 
           && Price > 0 
           && Volume > 0 
           && Timestamp != default;
};
