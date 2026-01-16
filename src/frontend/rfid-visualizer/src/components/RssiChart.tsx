import React from 'react';
import { LineChart, Line, XAxis, YAxis, CartesianGrid, Tooltip, Legend, ResponsiveContainer, ReferenceLine } from 'recharts';
import { ScaleData } from '../types';

interface RssiChartProps {
  scales: ScaleData[];
}

export const RssiChart: React.FC<RssiChartProps> = ({ scales }) => {
  // Przygotuj dane dla wykresu - ostatnie 50 odczytów
  const prepareChartData = () => {
    const allReads: { time: string; [key: string]: any }[] = [];
    const timeMap = new Map<string, any>();

    scales.forEach(scale => {
      scale.rssiHistory.forEach(read => {
        const timeKey = new Date(read.time).toLocaleTimeString('pl-PL', {
          hour: '2-digit',
          minute: '2-digit',
          second: '2-digit'
        });

        if (!timeMap.has(read.time)) {
          timeMap.set(read.time, { time: timeKey });
        }

        const entry = timeMap.get(read.time);
        entry[`waga${scale.port}`] = read.rssi;
      });
    });

    return Array.from(timeMap.values())
      .sort((a, b) => a.time.localeCompare(b.time))
      .slice(-50); // Last 50 points
  };

  const chartData = prepareChartData();

  const colors = ['#3b82f6', '#10b981', '#f59e0b']; // blue, green, amber

  return (
    <div className="bg-slate-800 rounded-lg shadow-lg p-6 border border-slate-700">
      <h2 className="text-xl font-bold text-white mb-4">Historia RSSI - Wszystkie Wagi</h2>

      <ResponsiveContainer width="100%" height={400}>
        <LineChart data={chartData}>
          <CartesianGrid strokeDasharray="3 3" stroke="#374151" />
          <XAxis
            dataKey="time"
            stroke="#9ca3af"
            tick={{ fill: '#9ca3af' }}
            angle={-45}
            textAnchor="end"
            height={80}
          />
          <YAxis
            stroke="#9ca3af"
            tick={{ fill: '#9ca3af' }}
            label={{ value: 'RSSI (dBm)', angle: -90, position: 'insideLeft', fill: '#9ca3af' }}
            domain={[-80, -20]}
          />
          <Tooltip
            contentStyle={{
              backgroundColor: '#1e293b',
              border: '1px solid #475569',
              borderRadius: '8px',
              color: '#fff'
            }}
          />
          <Legend
            wrapperStyle={{ color: '#fff' }}
          />

          {scales.map((scale, idx) => (
            <React.Fragment key={scale.port}>
              <Line
                type="monotone"
                dataKey={`waga${scale.port}`}
                name={scale.name}
                stroke={colors[idx % colors.length]}
                strokeWidth={2}
                dot={{ r: 3 }}
                activeDot={{ r: 5 }}
                connectNulls
              />
              <ReferenceLine
                y={scale.config.rssiThreshold}
                stroke={colors[idx % colors.length]}
                strokeDasharray="5 5"
                strokeOpacity={0.5}
                label={{
                  value: `Próg ${scale.name}`,
                  fill: colors[idx % colors.length],
                  fontSize: 12
                }}
              />
            </React.Fragment>
          ))}
        </LineChart>
      </ResponsiveContainer>

      <div className="mt-4 grid grid-cols-3 gap-4">
        {scales.map((scale, idx) => (
          <div key={scale.port} className="bg-slate-900/50 rounded-lg p-3 border border-slate-700">
            <div className="flex items-center gap-2 mb-1">
              <div
                className="w-3 h-3 rounded-full"
                style={{ backgroundColor: colors[idx % colors.length] }}
              />
              <span className="text-sm font-semibold text-white">{scale.name}</span>
            </div>
            <div className="text-xs text-gray-400">
              Próg: {scale.config.rssiThreshold} dBm
            </div>
            <div className="text-xs text-gray-400">
              Moc: {scale.config.transmitPower} dBm
            </div>
          </div>
        ))}
      </div>
    </div>
  );
};
