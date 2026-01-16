import React from 'react';
import { Activity, Wifi, WifiOff, Play, Square, RefreshCw } from 'lucide-react';
import { ReaderStatus } from '../types';

interface StatusBarProps {
  status: ReaderStatus;
  onConnect: () => void;
  onDisconnect: () => void;
  onStart: () => void;
  onStop: () => void;
}

export const StatusBar: React.FC<StatusBarProps> = ({
  status,
  onConnect,
  onDisconnect,
  onStart,
  onStop
}) => {
  return (
    <div className="bg-slate-800 rounded-lg shadow-lg p-4 border border-slate-700">
      <div className="flex items-center justify-between">
        {/* Left side - Status info */}
        <div className="flex items-center gap-6">
          <div className="flex items-center gap-2">
            {status.isConnected ? (
              <Wifi className="w-5 h-5 text-green-500" />
            ) : (
              <WifiOff className="w-5 h-5 text-red-500" />
            )}
            <div>
              <p className="text-sm font-semibold text-white">
                {status.isConnected ? 'Połączono' : 'Rozłączono'}
              </p>
              {status.model && (
                <p className="text-xs text-gray-400">
                  {status.model} {status.firmwareVersion && `v${status.firmwareVersion}`}
                </p>
              )}
            </div>
          </div>

          <div className="flex items-center gap-2">
            <Activity className={`w-5 h-5 ${status.isReading ? 'text-blue-500 animate-pulse' : 'text-gray-500'}`} />
            <div>
              <p className="text-sm font-semibold text-white">
                {status.isReading ? 'Odczyt aktywny' : 'Bezczynny'}
              </p>
              {status.lastReadTime && (
                <p className="text-xs text-gray-400">
                  Ostatni: {new Date(status.lastReadTime).toLocaleTimeString('pl-PL')}
                </p>
              )}
            </div>
          </div>

          <div className="bg-slate-900/50 rounded-lg px-4 py-2 border border-slate-700">
            <p className="text-xs text-gray-400">Całkowite odczyty</p>
            <p className="text-lg font-bold text-white">{status.totalTagsRead}</p>
          </div>

          <div className="bg-slate-900/50 rounded-lg px-4 py-2 border border-slate-700">
            <p className="text-xs text-gray-400">Unikalne tagi</p>
            <p className="text-lg font-bold text-blue-400">{status.uniqueTagsRead}</p>
          </div>
        </div>

        {/* Right side - Control buttons */}
        <div className="flex items-center gap-2">
          {!status.isConnected ? (
            <button
              onClick={onConnect}
              className="flex items-center gap-2 px-4 py-2 bg-green-600 hover:bg-green-700 text-white rounded-lg font-semibold transition-colors"
            >
              <Wifi className="w-4 h-4" />
              Połącz
            </button>
          ) : (
            <>
              <button
                onClick={onDisconnect}
                className="flex items-center gap-2 px-4 py-2 bg-red-600 hover:bg-red-700 text-white rounded-lg font-semibold transition-colors"
              >
                <WifiOff className="w-4 h-4" />
                Rozłącz
              </button>

              {!status.isReading ? (
                <button
                  onClick={onStart}
                  className="flex items-center gap-2 px-4 py-2 bg-blue-600 hover:bg-blue-700 text-white rounded-lg font-semibold transition-colors"
                >
                  <Play className="w-4 h-4" />
                  Rozpocznij odczyty
                </button>
              ) : (
                <button
                  onClick={onStop}
                  className="flex items-center gap-2 px-4 py-2 bg-orange-600 hover:bg-orange-700 text-white rounded-lg font-semibold transition-colors"
                >
                  <Square className="w-4 h-4" />
                  Zatrzymaj odczyty
                </button>
              )}
            </>
          )}
        </div>
      </div>

      {status.errorMessage && (
        <div className="mt-3 p-3 bg-red-900/30 border border-red-700 rounded-lg">
          <p className="text-sm text-red-400">{status.errorMessage}</p>
        </div>
      )}
    </div>
  );
};
