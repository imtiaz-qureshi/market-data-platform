using System.Threading.Channels;
using Microsoft.Extensions.Logging;

namespace MarketData.Domain;

/// <summary>
/// High-performance pipeline for processing market data ticks using channels.
/// Provides thread-safe, asynchronous data flow between producers and consumers.
/// </summary>
public class MarketDataPipeline
{
    private readonly ILogger<MarketDataPipeline>? _logger;
    private long _ticksProcessed;
    private long _ticksDropped;

    public MarketDataPipeline(ILogger<MarketDataPipeline>? logger = null)
    {
        _logger = logger;
        Channel = System.Threading.Channels.Channel.CreateUnbounded<Tick>();
    }

    /// <summary>
    /// The underlying channel for tick data flow.
    /// </summary>
    public Channel<Tick> Channel { get; }

    /// <summary>
    /// Total number of ticks successfully processed.
    /// </summary>
    public long TicksProcessed => _ticksProcessed;

    /// <summary>
    /// Total number of ticks dropped due to validation or other errors.
    /// </summary>
    public long TicksDropped => _ticksDropped;

    /// <summary>
    /// Publishes a tick to the pipeline with validation.
    /// </summary>
    public async Task<bool> PublishTickAsync(Tick tick, CancellationToken cancellationToken = default)
    {
        try
        {
            if (!tick.IsValid())
            {
                Interlocked.Increment(ref _ticksDropped);
                _logger?.LogWarning("Invalid tick dropped: {Symbol} {Price} {Volume}", 
                    tick.Symbol, tick.Price, tick.Volume);
                return false;
            }

            await Channel.Writer.WriteAsync(tick, cancellationToken);
            Interlocked.Increment(ref _ticksProcessed);
            return true;
        }
        catch (Exception ex)
        {
            Interlocked.Increment(ref _ticksDropped);
            _logger?.LogError(ex, "Failed to publish tick for {Symbol}", tick.Symbol);
            return false;
        }
    }

    /// <summary>
    /// Gets pipeline statistics for monitoring.
    /// </summary>
    public PipelineStats GetStats() => new(TicksProcessed, TicksDropped);
}

/// <summary>
/// Pipeline performance statistics.
/// </summary>
public record PipelineStats(long TicksProcessed, long TicksDropped);
