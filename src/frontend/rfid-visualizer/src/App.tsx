import React, { useEffect, useState, useCallback } from 'react';
import { ScaleCard } from './components/ScaleCard';
import { RssiChart } from './components/RssiChart';
import { StatusBar } from './components/StatusBar';
import { SignalRService } from './services/signalrService';
import { ApiService } from './services/apiService';
import { ReaderStatus, TagReadEvent, ScaleData, AntennaConfig } from './types';
import { Waves } from 'lucide-react';

const signalrService = new SignalRService();
const apiService = new ApiService();

function App() {
  const [status, setStatus] = useState<ReaderStatus>({
    isConnected: false,
    isReading: false,
    totalTagsRead: 0,
    uniqueTagsRead: 0
  });

  const [scales, setScales] = useState<ScaleData[]>([
    {
      port: 1,
      name: 'Waga 1',
      recentTags: [],
      rssiHistory: [],
      config: {
        port: 1,
        name: 'Waga 1',
        enabled: true,
        transmitPower: 27.0,
        rssiThreshold: -60.0,
        session: 'S0'
      }
    },
    {
      port: 2,
      name: 'Waga 2',
      recentTags: [],
      rssiHistory: [],
      config: {
        port: 2,
        name: 'Waga 2',
        enabled: true,
        transmitPower: 27.0,
        rssiThreshold: -60.0,
        session: 'S0'
      }
    },
    {
      port: 3,
      name: 'Waga 3',
      recentTags: [],
      rssiHistory: [],
      config: {
        port: 3,
        name: 'Waga 3',
        enabled: true,
        transmitPower: 27.0,
        rssiThreshold: -60.0,
        session: 'S0'
      }
    }
  ]);

  // Initialize SignalR and load configuration
  useEffect(() => {
    const init = async () => {
      // Start SignalR connection
      await signalrService.start();

      // Load initial status and configuration
      try {
        const currentStatus = await apiService.getStatus();
        setStatus(currentStatus);

        const antennas = await apiService.getAntennas();
        setScales(prevScales =>
          prevScales.map(scale => {
            const antennaConfig = antennas.find(a => a.port === scale.port);
            return antennaConfig
              ? { ...scale, config: antennaConfig, name: antennaConfig.name }
              : scale;
          })
        );
      } catch (error) {
        console.error('Błąd inicjalizacji:', error);
      }
    };

    init();

    // Cleanup on unmount
    return () => {
      signalrService.stop();
    };
  }, []);

  // Setup SignalR event handlers
  useEffect(() => {
    signalrService.onTagRead(handleTagRead);
    signalrService.onStatusChange(setStatus);
  }, []);

  const handleTagRead = useCallback((tagRead: TagReadEvent) => {
    setScales(prevScales =>
      prevScales.map(scale => {
        if (scale.port === tagRead.antennaPort) {
          // Add to recent tags (keep last 10)
          const recentTags = [tagRead, ...scale.recentTags].slice(0, 10);

          // Add to RSSI history (keep last 100)
          const rssiHistory = [
            ...scale.rssiHistory,
            {
              time: tagRead.timestamp,
              rssi: tagRead.rssi,
              tagId: tagRead.tagId
            }
          ].slice(-100);

          return { ...scale, recentTags, rssiHistory };
        }
        return scale;
      })
    );
  }, []);

  const handleConnect = async () => {
    try {
      await apiService.connect();
    } catch (error) {
      console.error('Błąd połączenia:', error);
    }
  };

  const handleDisconnect = async () => {
    try {
      await apiService.disconnect();
    } catch (error) {
      console.error('Błąd rozłączenia:', error);
    }
  };

  const handleStart = async () => {
    try {
      await apiService.startReading();
    } catch (error) {
      console.error('Błąd rozpoczęcia odczytów:', error);
    }
  };

  const handleStop = async () => {
    try {
      await apiService.stopReading();
    } catch (error) {
      console.error('Błąd zatrzymania odczytów:', error);
    }
  };

  const handleConfigChange = async (
    port: number,
    field: 'transmitPower' | 'rssiThreshold',
    value: number
  ) => {
    // Update local state immediately for responsive UI
    setScales(prevScales =>
      prevScales.map(scale => {
        if (scale.port === port) {
          return {
            ...scale,
            config: { ...scale.config, [field]: value }
          };
        }
        return scale;
      })
    );

    // Debounce API call
    try {
      if (field === 'transmitPower') {
        await apiService.updateAntennaPower(port, value);
      } else {
        await apiService.updateAntennaThreshold(port, value);
      }
    } catch (error) {
      console.error(`Błąd aktualizacji ${field}:`, error);
    }
  };

  return (
    <div className="min-h-screen bg-slate-900 p-6">
      <div className="max-w-[1920px] mx-auto space-y-6">
        {/* Header */}
        <div className="flex items-center gap-3 mb-6">
          <Waves className="w-8 h-8 text-blue-400" />
          <div>
            <h1 className="text-3xl font-bold text-white">
              RFID Zebra FX9600 - System Wizualizacji Wag
            </h1>
            <p className="text-gray-400">
              Monitoring 3 wag najazdowych z kontrolą mocy i progów detekcji RSSI
            </p>
          </div>
        </div>

        {/* Status Bar */}
        <StatusBar
          status={status}
          onConnect={handleConnect}
          onDisconnect={handleDisconnect}
          onStart={handleStart}
          onStop={handleStop}
        />

        {/* RSSI Chart */}
        <RssiChart scales={scales} />

        {/* Scale Cards Grid */}
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
          {scales.map(scale => (
            <ScaleCard
              key={scale.port}
              scale={scale}
              onConfigChange={handleConfigChange}
            />
          ))}
        </div>

        {/* Info Panel */}
        <div className="bg-slate-800 rounded-lg shadow-lg p-6 border border-slate-700">
          <h2 className="text-xl font-bold text-white mb-4">Informacje o systemie</h2>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4 text-sm">
            <div>
              <h3 className="font-semibold text-blue-400 mb-2">Opis problemu:</h3>
              <p className="text-gray-300">
                System monitoruje 3 wagi najazdowe z czytnikami RFID. Głównym problemem są
                odbicia fali RF od naczep tirów, które mogą powodować błędne odczyty
                (np. tag z wagi 3 może być wykryty jako waga 2).
              </p>
            </div>
            <div>
              <h3 className="font-semibold text-blue-400 mb-2">Rozwiązanie:</h3>
              <ul className="list-disc list-inside text-gray-300 space-y-1">
                <li>Kontrola mocy nadawania per antena (0-33 dBm)</li>
                <li>Progi RSSI filtrujące słabe sygnały (odbicia)</li>
                <li>Real-time wizualizacja siły sygnału</li>
                <li>Historia RSSI dla analizy trendów</li>
              </ul>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}

export default App;
