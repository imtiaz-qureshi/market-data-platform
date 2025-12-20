import { useEffect, useState } from 'react';
import { connection, type Tick } from '../services/signalr';
import { PriceChart } from './PriceChart';
import { SymbolSelector } from './SymbolSelector';
import { HubConnectionState } from "@microsoft/signalr";

export const Dashboard: React.FC = () => {
  const [ticks, setTicks] = useState<Tick[]>([]);
  const [latestTick, setLatestTick] = useState<Tick | null>(null);
  const [connectionStatus, setConnectionStatus] = useState<string>('Connecting');
  const [selectedSymbol, setSelectedSymbol] = useState<string>('ALL');

  // Filter ticks based on selected symbol
  const filteredTicks = selectedSymbol === 'ALL' 
    ? ticks 
    : ticks.filter(tick => tick.symbol === selectedSymbol);

  // Get latest tick for selected symbol
  const displayTick = selectedSymbol === 'ALL' 
    ? latestTick 
    : [...ticks].reverse().find(tick => tick.symbol === selectedSymbol) || null;

  useEffect(() => {
    const handleTick = (tick: Tick) => {
      setLatestTick(tick);
      setTicks(prev => {
        const newTicks = [...prev, tick];
        // Keep last 100 ticks per symbol (500 total for 5 symbols)
        if (newTicks.length > 500) return newTicks.slice(newTicks.length - 500);
        return newTicks;
      });
    };

    const handleClose = () => setConnectionStatus('Disconnected');
    const handleReconnecting = () => setConnectionStatus('Reconnecting');
    const handleReconnected = () => setConnectionStatus('Connected');

    connection.on("tick", handleTick);
    connection.onclose(handleClose);
    connection.onreconnecting(handleReconnecting);
    connection.onreconnected(handleReconnected);

    if (connection.state === HubConnectionState.Disconnected) {
      connection.start()
        .then(() => {
          console.log('SignalR Connected');
          setConnectionStatus('Connected');
        })
        .catch(err => {
          console.error('SignalR Connection Error: ', err);
          setConnectionStatus('Error');
        });
    } else if (connection.state === HubConnectionState.Connected) {
       setConnectionStatus('Connected');
    }

    return () => {
      connection.off("tick", handleTick);
      // Note: connection.onclose/onreconnecting/onreconnected methods replace the single handler in SignalR JS client (callbacks),
      // there isn't a simple 'off' for lifecycle events in the same way as methods, but we can leave them or set to null ? 
      // Actually v2 client has onclose(callback). It adds a callback.
      // We generally shouldn't remove global lifecycle listeners if we want them to persist, 
      // BUT if we set them here, we might duplicate them?
      // SignalR JS client .onclose pushes to an array of callbacks.
      // We should probably NOT add them in useEffect every time if it's a global connection.
      // But we need to update LOCAL state (setConnectionStatus).
      
      // Since we can't easily remove anonymous lifecycle callbacks (without reference), 
      // and we shouldn't stop the global connection.
      // We will just remove the 'tick' handler which is the high frequency one.
      
      // Removing connection.stop() is the critical fix for the AbortError.
    };
  }, []);

  return (
    <div className="dashboard">
      <header>
        <h1>Market Data Platform</h1>
        <div className="header-controls">
          <SymbolSelector 
            selectedSymbol={selectedSymbol}
            onSymbolChange={setSelectedSymbol}
          />
          <div className="status">
            <span className={`indicator ${connectionStatus === 'Connected' ? 'active' : ''} ${connectionStatus === 'Error' ? 'error' : ''}`}></span>
            {connectionStatus === 'Connected' && latestTick ? 'Live' : connectionStatus}
          </div>
        </div>
      </header>

      <div className="stats-grid">
        <div className="card">
          <h3>Symbol</h3>
          <div className="value">{displayTick?.symbol || '--'}</div>
        </div>
        <div className="card">
          <h3>Price</h3>
          <div className="value">${displayTick?.price.toFixed(2) || '--'}</div>
        </div>
        <div className="card">
          <h3>Volume</h3>
          <div className="value">{displayTick?.volume || '--'}</div>
        </div>
        <div className="card">
          <h3>VWAP</h3>
          <div className="value">${displayTick?.vwap.toFixed(2) || '--'}</div>
        </div>
      </div>

      <div className="chart-container card">
        <h3>Live Price & VWAP {selectedSymbol !== 'ALL' ? `- ${selectedSymbol}` : ''}</h3>
        <PriceChart data={filteredTicks} />
      </div>
    </div>
  );
};
