using System.Collections.Concurrent;

namespace MarketData.Analytics;

/// <summary>
/// Thread-safe Volume Weighted Average Price (VWAP) calculator.
/// VWAP is a trading benchmark that gives the average price a security has traded at 
/// throughout the day, based on both volume and price.
/// </summary>
public class VwapCalculator
{
    private readonly object _lock = new();
    private decimal _cumulativePriceVolume;
    private decimal _cumulativeVolume;
    private int _tickCount;
    private DateTime _lastUpdate;

    /// <summary>
    /// Updates the VWAP calculation with a new price and volume.
    /// </summary>
    /// <param name="price">The trade price</param>
    /// <param name="volume">The trade volume</param>
    /// <returns>The updated VWAP value</returns>
    public decimal Update(decimal price, decimal volume)
    {
        if (price <= 0 || volume <= 0)
            throw new ArgumentException("Price and volume must be positive values");

        lock (_lock)
        {
            _cumulativePriceVolume += price * volume;
            _cumulativeVolume += volume;
            _tickCount++;
            _lastUpdate = DateTime.UtcNow;

            return _cumulativeVolume > 0 ? _cumulativePriceVolume / _cumulativeVolume : 0;
        }
    }

    /// <summary>
    /// Gets the current VWAP value without updating.
    /// </summary>
    public decimal CurrentVwap
    {
        get
        {
            lock (_lock)
            {
                return _cumulativeVolume > 0 ? _cumulativePriceVolume / _cumulativeVolume : 0;
            }
        }
    }

    /// <summary>
    /// Gets statistics about the VWAP calculation.
    /// </summary>
    public VwapStats GetStats()
    {
        lock (_lock)
        {
            return new VwapStats(
                CurrentVwap,
                _cumulativeVolume,
                _tickCount,
                _lastUpdate
            );
        }
    }

    /// <summary>
    /// Resets the VWAP calculation (useful for daily resets).
    /// </summary>
    public void Reset()
    {
        lock (_lock)
        {
            _cumulativePriceVolume = 0;
            _cumulativeVolume = 0;
            _tickCount = 0;
            _lastUpdate = default;
        }
    }
}

/// <summary>
/// Statistics for VWAP calculation.
/// </summary>
public record VwapStats(
    decimal Vwap,
    decimal TotalVolume,
    int TickCount,
    DateTime LastUpdate
);
