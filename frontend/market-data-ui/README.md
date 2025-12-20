# Market Data UI

A modern, real-time market data dashboard built with React 19, TypeScript, and Vite. This application provides live visualization of market data streams with advanced analytics and responsive design.

## 🚀 Features

- **Real-time Data Streaming**: Live market data via SignalR WebSockets
- **Interactive Charts**: Dynamic price and volume visualization with Recharts
- **VWAP Analytics**: Real-time Volume Weighted Average Price calculations
- **Multi-Symbol Support**: Track multiple financial instruments simultaneously
- **Responsive Design**: Optimized for desktop, tablet, and mobile devices
- **Type Safety**: Full TypeScript implementation for robust development
- **Modern Architecture**: React 19 with hooks and functional components

## 🛠️ Technology Stack

- **React 19**: Latest React with concurrent features
- **TypeScript**: Type-safe JavaScript development
- **Vite**: Fast build tool and development server
- **SignalR**: Real-time communication with backend
- **Recharts**: Responsive chart library for data visualization
- **ESLint**: Code quality and consistency
- **CSS Modules**: Scoped styling (future enhancement)

## 📋 Prerequisites

- Node.js 18 or higher
- npm or yarn package manager
- Market Data API running (backend service)

## 🚀 Quick Start

### Development Setup

1. **Install dependencies**
   ```bash
   npm install
   ```

2. **Configure environment**
   ```bash
   # Create .env.local file
   VITE_API_BASE_URL=http://localhost:5001
   VITE_SIGNALR_HUB_URL=ws://localhost:5001/marketHub
   ```

3. **Start development server**
   ```bash
   npm run dev
   ```

4. **Open browser**
   Navigate to `http://localhost:5173`

### Production Build

```bash
# Build for production
npm run build

# Preview production build
npm run preview

# Serve with static server
npx serve dist
```

## 📁 Project Structure

```
src/
├── components/           # Reusable UI components
│   ├── Dashboard.tsx    # Main dashboard component
│   ├── TickChart.tsx    # Price chart component
│   └── TickTable.tsx    # Data table component
├── services/            # API and SignalR services
│   ├── signalr.ts      # SignalR connection management
│   └── api.ts          # REST API client
├── types/              # TypeScript type definitions
│   └── market-data.ts  # Market data interfaces
├── hooks/              # Custom React hooks
│   └── useSignalR.ts   # SignalR connection hook
├── utils/              # Utility functions
│   └── formatters.ts   # Data formatting utilities
├── App.tsx             # Root application component
├── main.tsx           # Application entry point
└── index.css          # Global styles
```

## 🔧 Configuration

### Environment Variables

Create a `.env.local` file in the project root:

```bash
# API Configuration
VITE_API_BASE_URL=http://localhost:5001
VITE_SIGNALR_HUB_URL=ws://localhost:5001/marketHub

# Feature Flags
VITE_ENABLE_DEBUG_MODE=false
VITE_ENABLE_MOCK_DATA=false

# UI Configuration
VITE_CHART_UPDATE_INTERVAL=100
VITE_MAX_DATA_POINTS=1000
```

### Build Configuration

The application uses Vite for building and development. Key configurations:

```typescript
// vite.config.ts
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      '/api': 'http://localhost:5001'
    }
  },
  build: {
    outDir: 'dist',
    sourcemap: true,
    rollupOptions: {
      output: {
        manualChunks: {
          vendor: ['react', 'react-dom'],
          charts: ['recharts'],
          signalr: ['@microsoft/signalr']
        }
      }
    }
  }
});
```

## 🎨 Component Architecture

### Dashboard Component

The main dashboard orchestrates the entire application:

```typescript
interface DashboardProps {
  symbols?: string[];
  autoConnect?: boolean;
}

export const Dashboard: React.FC<DashboardProps> = ({
  symbols = ['AAPL', 'MSFT', 'GOOGL'],
  autoConnect = true
}) => {
  // Component implementation
};
```

### SignalR Integration

Real-time data connection management:

```typescript
const useSignalR = (hubUrl: string) => {
  const [connection, setConnection] = useState<HubConnection | null>(null);
  const [isConnected, setIsConnected] = useState(false);
  
  useEffect(() => {
    const newConnection = new HubConnectionBuilder()
      .withUrl(hubUrl)
      .withAutomaticReconnect()
      .build();
      
    setConnection(newConnection);
  }, [hubUrl]);
  
  return { connection, isConnected };
};
```

## 📊 Data Visualization

### Chart Components

Interactive charts using Recharts:

```typescript
interface TickChartProps {
  data: TickData[];
  symbol: string;
  height?: number;
}

export const TickChart: React.FC<TickChartProps> = ({
  data,
  symbol,
  height = 300
}) => {
  return (
    <ResponsiveContainer width="100%" height={height}>
      <LineChart data={data}>
        <XAxis dataKey="timestamp" />
        <YAxis />
        <Tooltip />
        <Line type="monotone" dataKey="price" stroke="#8884d8" />
        <Line type="monotone" dataKey="vwap" stroke="#82ca9d" />
      </LineChart>
    </ResponsiveContainer>
  );
};
```

## 🧪 Testing

### Unit Tests

```bash
# Run tests
npm test

# Run tests with coverage
npm run test:coverage

# Run tests in watch mode
npm run test:watch
```

### E2E Tests

```bash
# Install Playwright
npm install -D @playwright/test

# Run E2E tests
npm run test:e2e
```

## 🚀 Performance Optimization

### Code Splitting

Automatic code splitting with Vite:

```typescript
// Lazy load components
const Dashboard = lazy(() => import('./components/Dashboard'));
const Analytics = lazy(() => import('./components/Analytics'));

// Use with Suspense
<Suspense fallback={<Loading />}>
  <Dashboard />
</Suspense>
```

### Data Management

Efficient data handling for real-time updates:

```typescript
const useTickData = (maxDataPoints = 1000) => {
  const [ticks, setTicks] = useState<TickData[]>([]);
  
  const addTick = useCallback((newTick: TickData) => {
    setTicks(prev => {
      const updated = [...prev, newTick];
      return updated.length > maxDataPoints 
        ? updated.slice(-maxDataPoints)
        : updated;
    });
  }, [maxDataPoints]);
  
  return { ticks, addTick };
};
```

## 🔒 Security

### Content Security Policy

```html
<meta http-equiv="Content-Security-Policy" 
      content="default-src 'self'; 
               connect-src 'self' ws://localhost:5001 wss://localhost:5001;
               script-src 'self' 'unsafe-inline';
               style-src 'self' 'unsafe-inline';">
```

### Environment Variable Validation

```typescript
const config = {
  apiBaseUrl: import.meta.env.VITE_API_BASE_URL || 'http://localhost:5001',
  signalRUrl: import.meta.env.VITE_SIGNALR_HUB_URL || 'ws://localhost:5001/marketHub'
};

// Validate required configuration
if (!config.apiBaseUrl || !config.signalRUrl) {
  throw new Error('Missing required environment variables');
}
```

## 📱 Responsive Design

Mobile-first responsive design:

```css
/* Mobile first */
.dashboard {
  display: flex;
  flex-direction: column;
  gap: 1rem;
  padding: 1rem;
}

/* Tablet */
@media (min-width: 768px) {
  .dashboard {
    flex-direction: row;
    padding: 2rem;
  }
}

/* Desktop */
@media (min-width: 1024px) {
  .dashboard {
    gap: 2rem;
    max-width: 1200px;
    margin: 0 auto;
  }
}
```

## 🚀 Deployment

### Docker Deployment

```dockerfile
FROM node:18-alpine AS build
WORKDIR /app
COPY package*.json ./
RUN npm ci --only=production
COPY . .
RUN npm run build

FROM nginx:alpine
COPY --from=build /app/dist /usr/share/nginx/html
COPY nginx.conf /etc/nginx/nginx.conf
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
```

### Static Hosting

Deploy to Vercel, Netlify, or AWS S3:

```bash
# Build for production
npm run build

# Deploy to Vercel
npx vercel --prod

# Deploy to Netlify
npx netlify deploy --prod --dir=dist
```

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

### Code Style

- Use TypeScript for all new code
- Follow React hooks patterns
- Implement proper error boundaries
- Add unit tests for new components
- Update documentation for API changes

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](../../LICENSE) file for details.
