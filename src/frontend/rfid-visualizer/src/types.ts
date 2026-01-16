export interface TagReadEvent {
  tagId: string;
  antennaPort: number;
  rssi: number;
  phase?: number;
  channel?: number;
  seenCount: number;
  timestamp: string;
  isAboveThreshold: boolean;
  scaleName?: string;
}

export interface AntennaConfig {
  port: number;
  name: string;
  enabled: boolean;
  transmitPower: number;
  rssiThreshold: number;
  session: string;
}

export interface ReaderConfig {
  ipAddress: string;
  port: number;
  antennas: AntennaConfig[];
  reportInterval: number;
  operationMode: string;
}

export interface ReaderStatus {
  isConnected: boolean;
  isReading: boolean;
  totalTagsRead: number;
  uniqueTagsRead: number;
  lastReadTime?: string;
  firmwareVersion?: string;
  model?: string;
  errorMessage?: string;
}

export interface ScaleData {
  port: number;
  name: string;
  recentTags: TagReadEvent[];
  rssiHistory: { time: string; rssi: number; tagId: string }[];
  config: AntennaConfig;
}
