# Development Guide

## Getting Started

This guide helps developers set up their environment and contribute to the Market Data Platform.

## Prerequisites

### Required Software

- **.NET 9.0 SDK**: [Download](https://dotnet.microsoft.com/download/dotnet/9.0)
- **Node.js 18+**: [Download](https://nodejs.org/)
- **Git**: [Download](https://git-scm.com/)
- **Docker Desktop**: [Download](https://www.docker.com/products/docker-desktop)

### Recommended Tools

- **Visual Studio 2022** or **VS Code** with C# extension
- **Postman** or **Insomnia** for API testing
- **Redis Desktop Manager** for cache inspection (future)

### IDE Extensions

**VS Code**:
- C# for Visual Studio Code
- TypeScript and JavaScript Language Features
- Docker
- GitLens
- Prettier - Code formatter
- ESLint

**Visual Studio 2022**:
- Web Essentials
- Productivity Power Tools
- CodeMaid

## Project Structure

```
market-data-platform/
├── backend/                          # .NET Backend
│   ├── MarketData.Domain/           # Core domain models
│   ├── MarketData.Analytics/        # Analytics calculations
│   ├── MarketData.Ingestion/        # Data ingestion services
│   ├── MarketData.Api/              # Web API and SignalR
│   └── MarketDataPlatform.sln       # Solution file
├── frontend/                        # React Frontend
│   └── market-data-ui/              # React TypeScript app
├── docs/                            # Documentation
├── docker-compose.yml               # Local development
├── Dockerfile.backend               # Backend container
├── Dockerfile.frontend              # Frontend container
└── README.md                        # Project overview
```

## Development Setup

### 1. Clone Repository

```bash
git clone <repository-url>
cd market-data-platform
```

### 2. Backend Setup

```bash
cd backend

# Restore NuGet packages
dotnet restore

# Build solution
dotnet build

# Run tests (when available)
dotnet test

# Start the API
cd MarketData.Api
dotnet run
```

The API will be available at `https://localhost:5001`

### 3. Frontend Setup

```bash
cd frontend/market-data-ui

# Install dependencies
npm install

# Start development server
npm run dev
```

The UI will be available at `http://localhost:5173`

### 4. Docker Development

```bash
# Build and run all services
docker-compose up --build

# Run in background
docker-compose up -d

# View logs
docker-compose logs -f

# Stop services
docker-compose down
```

## Code Standards

### C# Coding Standards

**Naming Conventions**:
```csharp
// Classes, Methods, Properties - PascalCase
public class MarketDataPipeline
{
    public decimal CurrentPrice { get; set; }
    
    public async Task ProcessTickAsync(Tick tick)
    {
        // Implementation
    }
}

// Fields, Parameters, Local Variables - camelCase
private readonly ILogger _logger;
public void UpdatePrice(decimal newPrice)
{
    var previousPrice = _currentPrice;
    // Implementation
}

// Constants - PascalCase
public const int MaxRetryAttempts = 3;
```

**File Organization**:
```csharp
// 1. Using statements (grouped and sorted)
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

// 2. Namespace
namespace MarketData.Domain;

// 3. Class with XML documentation
/// <summary>
/// Represents a market data tick with price and volume information.
/// </summary>
public class Tick
{
    // 4. Properties first
    public string Symbol { get; init; }
    
    // 5. Constructors
    public Tick(string symbol, decimal price)
    {
        Symbol = symbol;
        Price = price;
    }
    
    // 6. Methods
    public bool IsValid() => !string.IsNullOrEmpty(Symbol) && Price > 0;
}
```

### TypeScript/React Standards

**Component Structure**:
```typescript
// 1. Imports
import React, { useState, useEffect } from 'react';
import { HubConnection } from '@microsoft/signalr';

// 2. Types/Interfaces
interface TickData {
  symbol: string;
  price: number;
  volume: number;
  timestamp: string;
  vwap: number;
}

interface Props {
  connection: HubConnection;
}

// 3. Component
export const TickDisplay: React.FC<Props> = ({ connection }) => {
  // State
  const [ticks, setTicks] = useState<TickData[]>([]);
  
  // Effects
  useEffect(() => {
    // Setup SignalR listener
  }, [connection]);
  
  // Render
  return (
    <div className="tick-display">
      {/* Component JSX */}
    </div>
  );
};
```

**Naming Conventions**:
- Components: PascalCase (`TickDisplay`)
- Files: kebab-case (`tick-display.tsx`)
- Variables/Functions: camelCase (`currentPrice`)
- Constants: UPPER_SNAKE_CASE (`MAX_RETRY_ATTEMPTS`)

## Testing Strategy

### Backend Testing

**Unit Tests**:
```csharp
[TestClass]
public class VwapCalculatorTests
{
    [TestMethod]
    public void Update_WithValidData_ReturnsCorrectVwap()
    {
        // Arrange
        var calculator = new VwapCalculator();
        
        // Act
        var result = calculator.Update(100m, 10m);
        
        // Assert
        Assert.AreEqual(100m, result);
    }
    
    [TestMethod]
    public void Update_WithMultipleTicks_CalculatesCorrectVwap()
    {
        // Arrange
        var calculator = new VwapCalculator();
        
        // Act
        calculator.Update(100m, 10m); // 100 * 10 = 1000
        var result = calculator.Update(110m, 20m); // 110 * 20 = 2200, total = 3200, volume = 30
        
        // Assert
        Assert.AreEqual(106.67m, Math.Round(result, 2));
    }
}
```

**Integration Tests**:
```csharp
[TestClass]
public class MarketDataPipelineIntegrationTests
{
    private WebApplicationFactory<Program> _factory;
    private HttpClient _client;
    
    [TestInitialize]
    public void Setup()
    {
        _factory = new WebApplicationFactory<Program>();
        _client = _factory.CreateClient();
    }
    
    [TestMethod]
    public async Task HealthCheck_ReturnsHealthy()
    {
        // Act
        var response = await _client.GetAsync("/health");
        
        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        Assert.IsTrue(content.Contains("Healthy"));
    }
}
```

### Frontend Testing

**Component Tests**:
```typescript
import { render, screen } from '@testing-library/react';
import { TickDisplay } from './TickDisplay';

describe('TickDisplay', () => {
  it('renders tick data correctly', () => {
    const mockConnection = {} as HubConnection;
    
    render(<TickDisplay connection={mockConnection} />);
    
    expect(screen.getByText('Market Data')).toBeInTheDocument();
  });
});
```

**E2E Tests** (Playwright):
```typescript
import { test, expect } from '@playwright/test';

test('market data dashboard loads', async ({ page }) => {
  await page.goto('http://localhost:3000');
  
  await expect(page.locator('h1')).toContainText('Market Data Platform');
  await expect(page.locator('.chart-container')).toBeVisible();
});
```

## Debugging

### Backend Debugging

**Visual Studio**:
1. Set breakpoints in code
2. Press F5 to start debugging
3. Use Debug Console for expressions

**VS Code**:
```json
// .vscode/launch.json
{
  "version": "0.2.0",
  "configurations": [
    {
      "name": ".NET Core Launch (web)",
      "type": "coreclr",
      "request": "launch",
      "preLaunchTask": "build",
      "program": "${workspaceFolder}/backend/MarketData.Api/bin/Debug/net9.0/MarketData.Api.dll",
      "args": [],
      "cwd": "${workspaceFolder}/backend/MarketData.Api",
      "stopAtEntry": false,
      "serverReadyAction": {
        "action": "openExternally",
        "pattern": "\\bNow listening on:\\s+(https?://\\S+)"
      },
      "env": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  ]
}
```

### Frontend Debugging

**Browser DevTools**:
- Use React Developer Tools extension
- Network tab for SignalR connections
- Console for JavaScript errors

**VS Code Debugging**:
```json
// .vscode/launch.json
{
  "name": "Launch Chrome",
  "request": "launch",
  "type": "chrome",
  "url": "http://localhost:5173",
  "webRoot": "${workspaceFolder}/frontend/market-data-ui/src"
}
```

## Performance Optimization

### Backend Performance

**Channel Optimization**:
```csharp
// Use bounded channels for backpressure
var options = new BoundedChannelOptions(1000)
{
    FullMode = BoundedChannelFullMode.Wait,
    SingleReader = true,
    SingleWriter = false
};

var channel = Channel.CreateBounded<Tick>(options);
```

**Memory Management**:
```csharp
// Use object pooling for high-frequency objects
public class TickPool : ObjectPool<Tick>
{
    public override Tick Get() => new Tick();
    public override void Return(Tick obj) { /* Reset object */ }
}
```

### Frontend Performance

**React Optimization**:
```typescript
// Use React.memo for expensive components
export const TickChart = React.memo<Props>(({ data }) => {
  return <Chart data={data} />;
});

// Use useMemo for expensive calculations
const processedData = useMemo(() => {
  return data.map(tick => ({
    ...tick,
    formattedPrice: formatCurrency(tick.price)
  }));
}, [data]);
```

## Git Workflow

### Branch Strategy

```
main
├── develop
│   ├── feature/add-technical-indicators
│   ├── feature/improve-ui-performance
│   └── bugfix/signalr-reconnection
└── release/v1.1.0
```

### Commit Messages

```bash
# Format: type(scope): description
feat(analytics): add moving average calculation
fix(ui): resolve chart rendering issue
docs(api): update SignalR documentation
test(domain): add unit tests for Tick validation
refactor(pipeline): improve channel performance
```

### Pull Request Process

1. **Create Feature Branch**:
   ```bash
   git checkout -b feature/add-new-indicator
   ```

2. **Make Changes and Commit**:
   ```bash
   git add .
   git commit -m "feat(analytics): add RSI indicator calculation"
   ```

3. **Push and Create PR**:
   ```bash
   git push origin feature/add-new-indicator
   # Create PR via GitHub/GitLab interface
   ```

4. **PR Requirements**:
   - All tests pass
   - Code review approved
   - Documentation updated
   - No merge conflicts

## Environment Configuration

### Development Environment Variables

```bash
# Backend (.env)
ASPNETCORE_ENVIRONMENT=Development
ASPNETCORE_URLS=https://localhost:5001;http://localhost:5000
SERILOG__MINIMUMLEVEL__DEFAULT=Debug

# Frontend (.env.local)
VITE_API_BASE_URL=https://localhost:5001
VITE_SIGNALR_HUB_URL=wss://localhost:5001/marketHub
```

### Configuration Management

```csharp
// appsettings.Development.json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.AspNetCore.SignalR": "Debug"
    }
  },
  "MarketData": {
    "SimulationSettings": {
      "TickIntervalMs": 100,
      "Symbols": ["AAPL", "MSFT", "GOOGL"]
    }
  }
}
```

## Common Development Tasks

### Adding a New Analytics Indicator

1. **Create Calculator Class**:
   ```csharp
   // MarketData.Analytics/MovingAverageCalculator.cs
   public class MovingAverageCalculator
   {
       private readonly Queue<decimal> _prices = new();
       private readonly int _period;
       
       public MovingAverageCalculator(int period)
       {
           _period = period;
       }
       
       public decimal Update(decimal price)
       {
           _prices.Enqueue(price);
           if (_prices.Count > _period)
               _prices.Dequeue();
               
           return _prices.Average();
       }
   }
   ```

2. **Update Consumer**:
   ```csharp
   // Add to MarketDataConsumer
   private readonly Dictionary<string, MovingAverageCalculator> _maCalculators = new();
   ```

3. **Add to Frontend**:
   ```typescript
   interface TickData {
     // ... existing properties
     movingAverage?: number;
   }
   ```

### Adding a New API Endpoint

1. **Create Controller**:
   ```csharp
   [ApiController]
   [Route("api/[controller]")]
   public class AnalyticsController : ControllerBase
   {
       [HttpGet("stats")]
       public IActionResult GetStats()
       {
           return Ok(new { /* stats */ });
       }
   }
   ```

2. **Register in Program.cs**:
   ```csharp
   builder.Services.AddControllers();
   app.MapControllers();
   ```

## Troubleshooting

### Common Issues

**SignalR Connection Issues**:
```bash
# Check if hub is accessible
curl -i -N -H "Connection: Upgrade" -H "Upgrade: websocket" \
  http://localhost:5001/marketHub
```

**Build Errors**:
```bash
# Clean and rebuild
dotnet clean
dotnet restore
dotnet build
```

**Frontend Issues**:
```bash
# Clear node modules and reinstall
rm -rf node_modules package-lock.json
npm install
```

### Debugging Tips

1. **Enable Detailed Logging**:
   ```json
   {
     "Logging": {
       "LogLevel": {
         "Default": "Debug",
         "Microsoft.AspNetCore.SignalR": "Trace"
       }
     }
   }
   ```

2. **Use Browser Network Tab**:
   - Monitor WebSocket frames
   - Check for connection drops
   - Verify message formats

3. **Performance Profiling**:
   ```bash
   # Use dotnet-trace for performance analysis
   dotnet tool install --global dotnet-trace
   dotnet trace collect --process-id <pid>
   ```

## Contributing Guidelines

### Code Review Checklist

- [ ] Code follows established patterns
- [ ] All tests pass
- [ ] Documentation updated
- [ ] Performance impact considered
- [ ] Security implications reviewed
- [ ] Error handling implemented
- [ ] Logging added where appropriate

### Definition of Done

- [ ] Feature implemented and tested
- [ ] Unit tests written and passing
- [ ] Integration tests updated
- [ ] Documentation updated
- [ ] Code reviewed and approved
- [ ] Performance benchmarks met
- [ ] Security review completed