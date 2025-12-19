using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using MarketData.Api.Hubs;
using MarketData.Domain;
using MarketData.Analytics;
using System.Collections.Concurrent;

namespace MarketData.Api.Workers;

/// <summary>
/// Background service that consumes market data from the pipeline and broadcasts 
/// real-time updates with analytics to connected clients via SignalR.
/// </summary>
public class MarketDataConsumer : BackgroundService
{
    private readonly MarketDataPipeline _pipeline;
    private readonly IHubContext<MarketHub> _hubContext;
    private readonly ILogger<MarketDataConsumer> _logger;
    private readonly ConcurrentDictionary<string, VwapCalculator> _vwapCalculators = new();
    private long _ticksProcessed;
    private long _broadcastErrors;

    public MarketDataConsumer(
        MarketDataPipeline pipeline, 
        IHubContext<MarketHub> hubContext,
        ILogger<MarketDataConsumer> logger)
    {
        _pipeline = pipeline;
        _hubContext = hubContext;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Market Data Consumer started");

        try
        {
            await foreach (var tick in _pipeline.Channel.Reader.ReadAllAsync(cancellationToken))
            {
                await ProcessTick(tick, cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Market Data Consumer stopped");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Market Data Consumer encountered an error");
            throw;
        }
    }

    private async Task ProcessTick(Tick tick, CancellationToken cancellationToken)
    {
        try
        {
            // Get or create VWAP calculator for this symbol
            var vwapCalculator = _vwapCalculators.GetOrAdd(tick.Symbol, _ => new VwapCalculator());

            // Update VWAP calculation
            var vwap = vwapCalculator.Update(tick.Price, tick.Volume);
            var vwapStats = vwapCalculator.GetStats();

            // Create enriched tick data
            var enrichedTick = new
            {
                Symbol = tick.Symbol,
                Price = tick.Price,
                Volume = tick.Volume,
                Timestamp = tick.Timestamp,
                Vwap = vwap,
                Analytics = new
                {
                    TotalVolume = vwapStats.TotalVolume,
                    TickCount = vwapStats.TickCount,
                    LastUpdate = vwapStats.LastUpdate
                }
            };

            // Broadcast to all connected clients
            await _hubContext.Clients.All.SendAsync("tick", enrichedTick, cancellationToken);

            Interlocked.Increment(ref _ticksProcessed);

            // Log periodic statistics
            if (_ticksProcessed % 1000 == 0)
            {
                _logger.LogInformation("Processed {TickCount} ticks, {ErrorCount} broadcast errors", 
                    _ticksProcessed, _broadcastErrors);
            }
        }
        catch (Exception ex)
        {
            Interlocked.Increment(ref _broadcastErrors);
            _logger.LogError(ex, "Error processing tick for symbol {Symbol}", tick.Symbol);
        }
    }

    /// <summary>
    /// Gets processing statistics for monitoring.
    /// </summary>
    public ConsumerStats GetStats() => new(_ticksProcessed, _broadcastErrors, _vwapCalculators.Count);

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Stopping Market Data Consumer...");
        await base.StopAsync(cancellationToken);
        _logger.LogInformation("Market Data Consumer stopped. Final stats: {Stats}", GetStats());
    }
}

/// <summary>
/// Consumer processing statistics.
/// </summary>
public record ConsumerStats(long TicksProcessed, long BroadcastErrors, int ActiveSymbols);
