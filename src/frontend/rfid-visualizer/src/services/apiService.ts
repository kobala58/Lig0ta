import { ReaderStatus, ReaderConfig, AntennaConfig } from '../types';

const API_BASE_URL = 'http://localhost:5000/api';

export class ApiService {
  // Reader control
  async getStatus(): Promise<ReaderStatus> {
    const response = await fetch(`${API_BASE_URL}/reader/status`);
    return response.json();
  }

  async connect(): Promise<void> {
    await fetch(`${API_BASE_URL}/reader/connect`, { method: 'POST' });
  }

  async disconnect(): Promise<void> {
    await fetch(`${API_BASE_URL}/reader/disconnect`, { method: 'POST' });
  }

  async startReading(): Promise<void> {
    await fetch(`${API_BASE_URL}/reader/start`, { method: 'POST' });
  }

  async stopReading(): Promise<void> {
    await fetch(`${API_BASE_URL}/reader/stop`, { method: 'POST' });
  }

  // Configuration
  async getConfiguration(): Promise<ReaderConfig> {
    const response = await fetch(`${API_BASE_URL}/config`);
    return response.json();
  }

  async updateConfiguration(config: ReaderConfig): Promise<void> {
    await fetch(`${API_BASE_URL}/config`, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(config)
    });
  }

  async getAntennas(): Promise<AntennaConfig[]> {
    const response = await fetch(`${API_BASE_URL}/config/antennas`);
    return response.json();
  }

  async getAntenna(port: number): Promise<AntennaConfig> {
    const response = await fetch(`${API_BASE_URL}/config/antennas/${port}`);
    return response.json();
  }

  async updateAntenna(port: number, config: AntennaConfig): Promise<void> {
    await fetch(`${API_BASE_URL}/config/antennas/${port}`, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(config)
    });
  }

  async updateAntennaPower(port: number, power: number): Promise<void> {
    await fetch(`${API_BASE_URL}/config/antennas/${port}/power`, {
      method: 'PATCH',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(power)
    });
  }

  async updateAntennaThreshold(port: number, threshold: number): Promise<void> {
    await fetch(`${API_BASE_URL}/config/antennas/${port}/threshold`, {
      method: 'PATCH',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(threshold)
    });
  }
}
