# Market Data Platform

A real-time market data processing and analytics platform built with .NET 9 and React, designed for enterprise-grade financial data streaming and analysis.

## 🏗️ Architecture Overview

The platform follows a microservices architecture with clear separation of concerns:

```
┌─────────────────┐    ┌──────────────────┐    ┌─────────────────┐
│   Data Sources  │───▶│  Ingestion Layer │───▶│ Processing Core │
└─────────────────┘    └──────────────────┘    └─────────────────┘
                                                         │
┌─────────────────┐    ┌──────────────────┐    ┌─────────────────┐
│   Frontend UI   │◀───│  API Gateway     │◀───│ Analytics Engine│
└─────────────────┘    └──────────────────┘    └─────────────────┘
```

### Core Components

- **MarketData.Domain**: Core business entities and domain logic
- **MarketData.Ingestion**: Data ingestion and simulation services
- **MarketData.Analytics**: Real-time analytics and calculations (VWAP, etc.)
- **MarketData.Api**: REST API and SignalR hub for real-time communication
- **Frontend**: React-based dashboard for data visualization

## 🚀 Features

- **Real-time Data Streaming**: High-throughput market data processing
- **Live Analytics**: VWAP (Volume Weighted Average Price) calculations
- **WebSocket Communication**: Real-time updates via SignalR
- **Scalable Architecture**: Modular design for enterprise scalability
- **Modern Tech Stack**: .NET 9, React 19, TypeScript

## 📋 Prerequisites

- .NET 9.0 SDK
- Node.js 18+ and npm
- Visual Studio 2022 or VS Code
- Git

## 🛠️ Quick Start

### Backend Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/imtiaz-qureshi/market-data-platform.git
   cd market-data-platform
   ```

2. **Build the solution**
   ```bash
   cd backend
   dotnet restore
   dotnet build
   ```

3. **Run the API**
   ```bash
   cd MarketData.Api
   dotnet run
   ```
   The API will be available at `https://localhost:5001`

### Frontend Setup

1. **Install dependencies**
   ```bash
   cd frontend/market-data-ui
   npm install
   ```

2. **Start development server**
   ```bash
   npm run dev
   ```
   The UI will be available at `http://localhost:5173`

## 🏢 Enterprise Features

### Security
- CORS configuration for cross-origin requests
- Input validation and sanitization
- Secure WebSocket connections

### Monitoring & Observability
- Structured logging with Serilog
- Health checks and metrics
- Performance monitoring

### Configuration Management
- Environment-based configuration
- Secure secrets management
- Feature flags support

### Scalability
- Async/await patterns throughout
- Channel-based message processing
- Horizontal scaling ready

## 📊 API Documentation

### SignalR Hub Endpoints

**Connection**: `/marketHub`

**Events**:
- `tick`: Real-time market data updates
  ```json
  {
    "symbol": "AAPL",
    "price": 150.25,
    "volume": 1000,
    "timestamp": "2025-12-18T10:30:00Z",
    "vwap": 149.87
  }
  ```

## 🧪 Testing

```bash
# Backend tests
cd backend
dotnet test

# Frontend tests
cd frontend/market-data-ui
npm test
```

## 📦 Deployment

### Environment Variables

The application supports the following environment variables:

**Frontend**:
- `VITE_BACKEND_URL`: Backend API URL (default: `http://127.0.0.1:5044`)
  - Development: Set in `frontend/market-data-ui/.env`
  - Docker: Automatically configured to use `http://localhost:5044`

**Backend**:
- `ASPNETCORE_ENVIRONMENT`: Environment (Development/Production)
- `ASPNETCORE_URLS`: URLs to bind to (default: `http://+:5044`)

### Docker Deployment
```bash
# Build and run with Docker Compose
docker-compose up --build
```

The docker-compose configuration automatically:
- Sets the frontend to connect to `http://localhost:5044`
- Configures internal container networking
- Exposes frontend on port 3000 and backend on port 5044

### Production Deployment
- Configure environment variables
- Set up reverse proxy (nginx/IIS)
- Configure SSL certificates
- Set up monitoring and logging

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🆘 Support

For enterprise support and consulting:
- Email: [imtiaz.qureshi@gmail.com]
- Documentation: [./]
- Issues: [GitHub Issues](../../issues)

---
 
**Built with ❤️ for the financial technology community**
