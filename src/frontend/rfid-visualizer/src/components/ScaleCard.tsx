import React from 'react';
import { Scale, Signal, AlertTriangle } from 'lucide-react';
import { ScaleData } from '../types';

interface ScaleCardProps {
  scale: ScaleData;
  onConfigChange: (port: number, field: 'transmitPower' | 'rssiThreshold', value: number) => void;
}

export const ScaleCard: React.FC<ScaleCardProps> = ({ scale, onConfigChange }) => {
  const getSignalColor = (rssi: number, threshold: number) => {
    if (rssi >= threshold) {
      if (rssi >= -40) return 'text-green-500';
      if (rssi >= -60) return 'text-yellow-500';
      return 'text-orange-500';
    }
    return 'text-gray-500';
  };

  const getSignalStrength = (rssi: number) => {
    if (rssi >= -40) return 'Silny';
    if (rssi >= -60) return 'Średni';
    if (rssi >= -80) return 'Słaby';
    return 'Bardzo słaby';
  };

  return (
    <div className="bg-slate-800 rounded-lg shadow-lg p-6 border border-slate-700">
      {/* Header */}
      <div className="flex items-center justify-between mb-4">
        <div className="flex items-center gap-3">
          <Scale className="w-6 h-6 text-blue-400" />
          <div>
            <h2 className="text-xl font-bold text-white">{scale.name}</h2>
            <p className="text-sm text-gray-400">Port {scale.port}</p>
          </div>
        </div>
        {!scale.config.enabled && (
          <span className="px-3 py-1 bg-red-900/30 text-red-400 text-sm rounded-full">
            Wyłączona
          </span>
        )}
      </div>

      {/* Configuration Controls */}
      <div className="grid grid-cols-2 gap-4 mb-6">
        <div>
          <label className="block text-sm font-medium text-gray-400 mb-2">
            Moc nadawania (dBm)
          </label>
          <input
            type="range"
            min="0"
            max="33"
            step="0.5"
            value={scale.config.transmitPower}
            onChange={(e) => onConfigChange(scale.port, 'transmitPower', parseFloat(e.target.value))}
            className="w-full h-2 bg-slate-700 rounded-lg appearance-none cursor-pointer"
          />
          <div className="flex justify-between text-xs text-gray-500 mt-1">
            <span>0</span>
            <span className="text-white font-semibold">{scale.config.transmitPower.toFixed(1)}</span>
            <span>33</span>
          </div>
        </div>

        <div>
          <label className="block text-sm font-medium text-gray-400 mb-2">
            Próg RSSI (dBm)
          </label>
          <input
            type="range"
            min="-80"
            max="-20"
            step="1"
            value={scale.config.rssiThreshold}
            onChange={(e) => onConfigChange(scale.port, 'rssiThreshold', parseFloat(e.target.value))}
            className="w-full h-2 bg-slate-700 rounded-lg appearance-none cursor-pointer"
          />
          <div className="flex justify-between text-xs text-gray-500 mt-1">
            <span>-80</span>
            <span className="text-white font-semibold">{scale.config.rssiThreshold.toFixed(0)}</span>
            <span>-20</span>
          </div>
        </div>
      </div>

      {/* Recent Tags */}
      <div>
        <h3 className="text-sm font-semibold text-gray-400 mb-3 flex items-center gap-2">
          <Signal className="w-4 h-4" />
          Ostatnie odczyty (ostatnie 10)
        </h3>
        <div className="space-y-2 max-h-64 overflow-y-auto">
          {scale.recentTags.length === 0 ? (
            <div className="text-center py-8 text-gray-500">
              <AlertTriangle className="w-8 h-8 mx-auto mb-2 opacity-50" />
              <p className="text-sm">Brak odczytów</p>
            </div>
          ) : (
            scale.recentTags.map((tag, idx) => (
              <div
                key={`${tag.tagId}-${idx}`}
                className={`p-3 rounded-lg border ${
                  tag.isAboveThreshold
                    ? 'bg-slate-700/50 border-slate-600'
                    : 'bg-slate-900/50 border-slate-700 opacity-60'
                }`}
              >
                <div className="flex items-center justify-between mb-1">
                  <span className="text-sm font-mono text-blue-400">
                    {tag.tagId.substring(0, 12)}...
                  </span>
                  <span className="text-xs text-gray-500">
                    {new Date(tag.timestamp).toLocaleTimeString('pl-PL')}
                  </span>
                </div>
                <div className="flex items-center justify-between">
                  <div className="flex items-center gap-2">
                    <Signal className={`w-4 h-4 ${getSignalColor(tag.rssi, scale.config.rssiThreshold)}`} />
                    <span className={`text-sm font-semibold ${getSignalColor(tag.rssi, scale.config.rssiThreshold)}`}>
                      {tag.rssi.toFixed(1)} dBm
                    </span>
                    <span className="text-xs text-gray-500">
                      ({getSignalStrength(tag.rssi)})
                    </span>
                  </div>
                  {!tag.isAboveThreshold && (
                    <span className="text-xs text-red-400">Poniżej progu</span>
                  )}
                </div>
              </div>
            ))
          )}
        </div>
      </div>
    </div>
  );
};
