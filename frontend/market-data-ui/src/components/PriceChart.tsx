
import {
  LineChart,
  Line,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  Legend,
  ResponsiveContainer
} from 'recharts';
import type { Tick } from '../services/signalr';

interface PriceChartProps {
  data: Tick[];
}

export const PriceChart: React.FC<PriceChartProps> = ({ data }) => {
  return (
    <ResponsiveContainer width="100%" height={400}>
      <LineChart
        data={data}
        margin={{
          top: 5,
          right: 30,
          left: 20,
          bottom: 5,
        }}
      >
        <CartesianGrid strokeDasharray="3 3" stroke="#444" />
        <XAxis 
            dataKey="timestamp" 
            tickFormatter={(str) => new Date(str).toLocaleTimeString()}
            stroke="#888"
        />
        <YAxis domain={['auto', 'auto']} stroke="#888" />
        <Tooltip 
            labelFormatter={(label) => new Date(label).toLocaleTimeString()}
            contentStyle={{ backgroundColor: '#333', border: 'none' }}
        />
        <Legend />
        <Line type="monotone" dataKey="price" stroke="#8884d8" dot={false} strokeWidth={2} activeDot={{ r: 8 }} name="Price" />
        <Line type="monotone" dataKey="vwap" stroke="#82ca9d" dot={false} strokeWidth={2} name="VWAP" />
      </LineChart>
    </ResponsiveContainer>
  );
};
