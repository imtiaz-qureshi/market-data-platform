using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MarketData.Domain;

namespace MarketData.Ingestion;

/// <summary>
/// Configuration settings for market data simulation.
/// </summary>
public class SimulationSettings
{
    public int TickIntervalMs { get; set; } = 200;
    public decimal InitialPrice { get; set; } = 100.0m;
    public decimal MaxPriceChange { get; set; } = 0.5m;
    public int MaxVolume { get; set; } = 100;
    public string[] Symbols { get; set; } = { "AAPL", "MSFT", "GOOGL", "AMZN", "TSLA" };
}

/// <summary>
/// Simulates real-time market data for testing and demonstration purposes.
/// Generates realistic price movements and volume data for multiple symbols.
/// </summary>
public class MarketDataSimulator : BackgroundService
{
    private readonly MarketDataPipeline _pipeline;
    private readonly ILogger<MarketDataSimulator> _logger;
    private readonly SimulationSettings _settings;
    private readonly Random _random = new();
    private readonly Dictionary<string, decimal> _currentPrices = new();

    public MarketDataSimulator(
        MarketDataPipeline pipeline, 
        ILogger<MarketDataSimulator> logger,
        IOptions<SimulationSettings> settings)
    {
        _pipeline = pipeline;
        _logger = logger;
        _settings = settings.Value;

        // Initialize prices for all symbols
        foreach (var symbol in _settings.Symbols)
        {
            _currentPrices[symbol] = _settings.InitialPrice + (decimal)(_random.NextDouble() * 20 - 10);
        }
    }

    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Market Data Simulator started with {SymbolCount} symbols", 
            _settings.Symbols.Length);

        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                // Generate ticks for all symbols
                var tasks = _settings.Symbols.Select(symbol => GenerateTickForSymbol(symbol, cancellationToken));
                await Task.WhenAll(tasks);

                await Task.Delay(_settings.TickIntervalMs, cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Market Data Simulator stopped");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Market Data Simulator encountered an error");
            throw;
        }
    }

    private async Task GenerateTickForSymbol(string symbol, CancellationToken cancellationToken)
    {
        try
        {
            // Generate realistic price movement
            var priceChange = (decimal)(_random.NextDouble() - 0.5) * _settings.MaxPriceChange;
            _currentPrices[symbol] = Math.Max(0.01m, _currentPrices[symbol] + priceChange);

            // Generate volume with some randomness
            var volume = _random.Next(1, _settings.MaxVolume + 1);

            var tick = Tick.Create(symbol, _currentPrices[symbol], volume);

            var success = await _pipeline.PublishTickAsync(tick, cancellationToken);
            if (!success)
            {
                _logger.LogWarning("Failed to publish tick for {Symbol}", symbol);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating tick for symbol {Symbol}", symbol);
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Stopping Market Data Simulator...");
        await base.StopAsync(cancellationToken);
        _logger.LogInformation("Market Data Simulator stopped");
    }
}
