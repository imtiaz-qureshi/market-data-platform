# API Documentation

## Overview

The Market Data Platform provides real-time market data streaming through SignalR WebSockets and RESTful health check endpoints.

## Base URLs

- **Development**: `http://localhost:5001`
- **Production**: `https://api.marketdata.ctredbridge.com`

## Authentication

Currently, the API operates without authentication for demonstration purposes. In production environments, implement:
- JWT token authentication
- API key validation
- Rate limiting per client

## Health Check Endpoints

### GET /health

Returns the overall health status of the application.

**Response**:
```json
{
  "status": "Healthy",
  "totalDuration": "00:00:00.0123456"
}
```

**Status Codes**:
- `200 OK`: Service is healthy
- `503 Service Unavailable`: Service is unhealthy

### GET /health/ready

Readiness probe endpoint for container orchestration.

**Response**:
```json
{
  "status": "Healthy"
}
```

### GET /health/live

Liveness probe endpoint for container orchestration.

**Response**:
```json
{
  "status": "Healthy"
}
```

## SignalR Hub

### Connection

**Endpoint**: `/marketHub`

**Supported Transports**:
- WebSockets (preferred)
- Server-Sent Events
- Long Polling (fallback)

### Client Connection Example

```javascript
import { HubConnectionBuilder, LogLevel } from '@microsoft/signalr';

const connection = new HubConnectionBuilder()
    .withUrl('http://localhost:5001/marketHub')
    .withAutomaticReconnect()
    .configureLogging(LogLevel.Information)
    .build();

await connection.start();
```

### Events

#### tick

Real-time market data tick event broadcast to all connected clients.

**Event Name**: `tick`

**Payload**:
```json
{
  "symbol": "AAPL",
  "price": 150.25,
  "volume": 1000,
  "timestamp": "2024-12-18T10:30:00.123Z",
  "vwap": 149.87,
  "analytics": {
    "totalVolume": 125000,
    "tickCount": 125,
    "lastUpdate": "2024-12-18T10:30:00.123Z"
  }
}
```

**Field Descriptions**:
- `symbol`: Stock symbol (e.g., "AAPL", "MSFT")
- `price`: Current trade price (decimal)
- `volume`: Trade volume (integer)
- `timestamp`: UTC timestamp of the tick (ISO 8601)
- `vwap`: Volume Weighted Average Price (decimal)
- `analytics.totalVolume`: Cumulative volume for the symbol
- `analytics.tickCount`: Total number of ticks processed
- `analytics.lastUpdate`: Last analytics update timestamp

**Client Subscription Example**:
```javascript
connection.on('tick', (data) => {
    console.log(`${data.symbol}: $${data.price} (VWAP: $${data.vwap})`);
    updateChart(data);
});
```

## Error Handling

### SignalR Connection Errors

```javascript
connection.onclose((error) => {
    console.error('Connection closed:', error);
    // Implement reconnection logic
});

connection.onreconnecting((error) => {
    console.warn('Reconnecting:', error);
});

connection.onreconnected((connectionId) => {
    console.info('Reconnected:', connectionId);
});
```

### HTTP Error Responses

```json
{
  "error": {
    "code": "INTERNAL_SERVER_ERROR",
    "message": "An unexpected error occurred",
    "timestamp": "2024-12-18T10:30:00.123Z",
    "traceId": "0HN7SPBF4QK0J:00000001"
  }
}
```

## Rate Limiting

**Current**: No rate limiting implemented
**Future**: 
- 1000 requests/minute per IP
- 10 concurrent SignalR connections per IP
- Burst allowance: 100 requests

## Data Models

### Tick

```typescript
interface Tick {
  symbol: string;        // 1-10 characters, alphanumeric
  price: number;         // Positive decimal, up to 4 decimal places
  volume: number;        // Positive integer
  timestamp: string;     // ISO 8601 UTC timestamp
  vwap: number;         // Volume Weighted Average Price
  analytics: Analytics;  // Additional analytics data
}
```

### Analytics

```typescript
interface Analytics {
  totalVolume: number;   // Cumulative volume
  tickCount: number;     // Total ticks processed
  lastUpdate: string;    // Last update timestamp
}
```

## Client Libraries

### JavaScript/TypeScript

```bash
npm install @microsoft/signalr
```

```typescript
import { HubConnectionBuilder } from '@microsoft/signalr';

class MarketDataClient {
  private connection: HubConnection;

  async connect(url: string): Promise<void> {
    this.connection = new HubConnectionBuilder()
      .withUrl(url)
      .withAutomaticReconnect()
      .build();

    await this.connection.start();
  }

  onTick(callback: (tick: Tick) => void): void {
    this.connection.on('tick', callback);
  }

  async disconnect(): Promise<void> {
    await this.connection.stop();
  }
}
```

### C#

```csharp
using Microsoft.AspNetCore.SignalR.Client;

public class MarketDataClient
{
    private HubConnection _connection;

    public async Task ConnectAsync(string url)
    {
        _connection = new HubConnectionBuilder()
            .WithUrl(url)
            .WithAutomaticReconnect()
            .Build();

        _connection.On<object>("tick", OnTickReceived);
        await _connection.StartAsync();
    }

    private void OnTickReceived(object tick)
    {
        // Process tick data
    }

    public async Task DisconnectAsync()
    {
        await _connection.StopAsync();
        await _connection.DisposeAsync();
    }
}
```

## Performance Characteristics

### Throughput
- **Ticks/second**: 10,000+ per symbol
- **Concurrent connections**: 1,000+ (tested)
- **Message size**: ~200 bytes per tick

### Latency
- **Processing**: <1ms pipeline latency
- **Network**: <50ms end-to-end (local network)
- **Analytics**: Real-time VWAP calculation

## Monitoring

### Metrics Available
- Connection count
- Messages per second
- Processing latency
- Error rates

### Logging
All API interactions are logged with structured logging:

```json
{
  "timestamp": "2024-12-18T10:30:00.123Z",
  "level": "Information",
  "messageTemplate": "Tick processed for {Symbol}",
  "properties": {
    "Symbol": "AAPL",
    "Price": 150.25,
    "Volume": 1000,
    "ProcessingTimeMs": 0.5
  }
}
```

## Versioning

**Current Version**: v1.0
**Versioning Strategy**: Semantic versioning (SemVer)
**Backward Compatibility**: Maintained for major versions

## Support

- **Documentation**: 
- **Status Page**: 
- **Support Email**: imtiaz.qureshi@gmail.com
- **GitHub Issues**: [github.com/imtiaz-qureshi/market-data-platform/issues](https://github.com/imtiaz-qureshi/market-data-platform/issues)