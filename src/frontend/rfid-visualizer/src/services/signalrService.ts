import * as signalR from '@microsoft/signalr';
import { TagReadEvent, ReaderStatus } from '../types';

export class SignalRService {
  private connection: signalR.HubConnection | null = null;
  private onTagReadCallback?: (tagRead: TagReadEvent) => void;
  private onStatusChangeCallback?: (status: ReaderStatus) => void;

  constructor() {
    this.connection = new signalR.HubConnectionBuilder()
      .withUrl('http://localhost:5000/rfidHub')
      .withAutomaticReconnect()
      .configureLogging(signalR.LogLevel.Information)
      .build();

    this.setupEventHandlers();
  }

  private setupEventHandlers() {
    if (!this.connection) return;

    this.connection.on('TagRead', (tagRead: TagReadEvent) => {
      if (this.onTagReadCallback) {
        this.onTagReadCallback(tagRead);
      }
    });

    this.connection.on('ReaderStatus', (status: ReaderStatus) => {
      if (this.onStatusChangeCallback) {
        this.onStatusChangeCallback(status);
      }
    });

    this.connection.onreconnecting(() => {
      console.log('SignalR: Ponowne łączenie...');
    });

    this.connection.onreconnected(() => {
      console.log('SignalR: Połączono ponownie');
    });

    this.connection.onclose(() => {
      console.log('SignalR: Rozłączono');
    });
  }

  async start() {
    if (!this.connection) return;

    try {
      await this.connection.start();
      console.log('SignalR: Połączono');
    } catch (error) {
      console.error('SignalR: Błąd połączenia:', error);
      // Retry after 5 seconds
      setTimeout(() => this.start(), 5000);
    }
  }

  async stop() {
    if (!this.connection) return;

    try {
      await this.connection.stop();
      console.log('SignalR: Zatrzymano');
    } catch (error) {
      console.error('SignalR: Błąd zatrzymania:', error);
    }
  }

  onTagRead(callback: (tagRead: TagReadEvent) => void) {
    this.onTagReadCallback = callback;
  }

  onStatusChange(callback: (status: ReaderStatus) => void) {
    this.onStatusChangeCallback = callback;
  }
}
