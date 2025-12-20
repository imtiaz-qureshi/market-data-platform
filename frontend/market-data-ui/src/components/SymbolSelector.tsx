interface SymbolSelectorProps {
  selectedSymbol: string;
  onSymbolChange: (symbol: string) => void;
}

const AVAILABLE_SYMBOLS = ['ALL', 'AAPL', 'MSFT', 'GOOGL', 'AMZN', 'TSLA'];

export const SymbolSelector: React.FC<SymbolSelectorProps> = ({ 
  selectedSymbol, 
  onSymbolChange 
}) => {
  return (
    <div className="symbol-selector">
      <label htmlFor="symbol-select">Symbol:</label>
      <select 
        id="symbol-select"
        value={selectedSymbol} 
        onChange={(e) => onSymbolChange(e.target.value)}
        className="symbol-dropdown"
      >
        {AVAILABLE_SYMBOLS.map(symbol => (
          <option key={symbol} value={symbol}>
            {symbol}
          </option>
        ))}
      </select>
    </div>
  );
};