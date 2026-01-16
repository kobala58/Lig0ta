# API Guide - RFID System

## Base URL

```
http://localhost:5000/api
```

## Authentication

Currently no authentication (add JWT for production).

## Endpoints

### Reader Control

#### Get Status

```http
GET /api/reader/status
```

Response:
```json
{
  "isConnected": true,
  "isReading": true,
  "totalTagsRead": 1523,
  "uniqueTagsRead": 45,
  "lastReadTime": "2026-01-16T12:34:56Z",
  "firmwareVersion": "3.10.30",
  "model": "FX9600",
  "errorMessage": null
}
```

#### Connect to Reader

```http
POST /api/reader/connect
```

Response:
```json
{
  "message": "Połączono z czytnikiem"
}
```

#### Disconnect from Reader

```http
POST /api/reader/disconnect
```

#### Start Reading

```http
POST /api/reader/start
```

#### Stop Reading

```http
POST /api/reader/stop
```

### Configuration

#### Get Full Configuration

```http
GET /api/config
```

Response:
```json
{
  "ipAddress": "192.168.1.100",
  "port": 5084,
  "antennas": [
    {
      "port": 1,
      "name": "Waga 1",
      "enabled": true,
      "transmitPower": 27.0,
      "rssiThreshold": -60.0,
      "session": "S0"
    },
    {
      "port": 2,
      "name": "Waga 2",
      "enabled": true,
      "transmitPower": 25.0,
      "rssiThreshold": -55.0,
      "session": "S0"
    },
    {
      "port": 3,
      "name": "Waga 3",
      "enabled": true,
      "transmitPower": 27.0,
      "rssiThreshold": -60.0,
      "session": "S0"
    }
  ],
  "reportInterval": 1000,
  "operationMode": "Inventory"
}
```

#### Update Configuration

```http
PUT /api/config
Content-Type: application/json

{
  "ipAddress": "192.168.1.100",
  "port": 5084,
  "antennas": [...],
  "reportInterval": 1000,
  "operationMode": "Inventory"
}
```

#### Get All Antennas

```http
GET /api/config/antennas
```

#### Get Single Antenna

```http
GET /api/config/antennas/{port}
```

Example:
```http
GET /api/config/antennas/1
```

Response:
```json
{
  "port": 1,
  "name": "Waga 1",
  "enabled": true,
  "transmitPower": 27.0,
  "rssiThreshold": -60.0,
  "session": "S0"
}
```

#### Update Antenna

```http
PUT /api/config/antennas/{port}
Content-Type: application/json

{
  "port": 1,
  "name": "Waga 1 - Przednia",
  "enabled": true,
  "transmitPower": 25.0,
  "rssiThreshold": -55.0,
  "session": "S1"
}
```

#### Update Antenna Power Only

```http
PATCH /api/config/antennas/{port}/power
Content-Type: application/json

25.5
```

Example:
```bash
curl -X PATCH http://localhost:5000/api/config/antennas/1/power \
  -H "Content-Type: application/json" \
  -d "25.5"
```

#### Update Antenna Threshold Only

```http
PATCH /api/config/antennas/{port}/threshold
Content-Type: application/json

-55.0
```

Example:
```bash
curl -X PATCH http://localhost:5000/api/config/antennas/1/threshold \
  -H "Content-Type: application/json" \
  -d "-55"
```

## SignalR Hub

### Connection

```typescript
import * as signalR from '@microsoft/signalr';

const connection = new signalR.HubConnectionBuilder()
  .withUrl('http://localhost:5000/rfidHub')
  .withAutomaticReconnect()
  .build();

await connection.start();
```

### Events

#### TagRead Event

Emitted when a tag is read.

```typescript
connection.on('TagRead', (tagRead) => {
  console.log('Tag read:', tagRead);
});
```

Event payload:
```json
{
  "tagId": "E2801170000002044D819B8C",
  "antennaPort": 1,
  "rssi": -45.3,
  "phase": 123.45,
  "channel": 915,
  "seenCount": 5,
  "timestamp": "2026-01-16T12:34:56.789Z",
  "isAboveThreshold": true,
  "scaleName": "Waga 1"
}
```

#### ReaderStatus Event

Emitted when reader status changes.

```typescript
connection.on('ReaderStatus', (status) => {
  console.log('Status:', status);
});
```

Event payload (same as GET /api/reader/status).

## Examples

### JavaScript/TypeScript

```typescript
// Connect to reader
await fetch('http://localhost:5000/api/reader/connect', {
  method: 'POST'
});

// Start reading
await fetch('http://localhost:5000/api/reader/start', {
  method: 'POST'
});

// Update antenna power
await fetch('http://localhost:5000/api/config/antennas/1/power', {
  method: 'PATCH',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify(25.0)
});

// Get status
const status = await fetch('http://localhost:5000/api/reader/status')
  .then(r => r.json());
console.log(status);
```

### Python

```python
import requests

# Connect
requests.post('http://localhost:5000/api/reader/connect')

# Start reading
requests.post('http://localhost:5000/api/reader/start')

# Update threshold
requests.patch(
    'http://localhost:5000/api/config/antennas/1/threshold',
    json=-55.0
)

# Get status
status = requests.get('http://localhost:5000/api/reader/status').json()
print(status)
```

### cURL

```bash
# Connect
curl -X POST http://localhost:5000/api/reader/connect

# Start reading
curl -X POST http://localhost:5000/api/reader/start

# Get status
curl http://localhost:5000/api/reader/status

# Update antenna power
curl -X PATCH http://localhost:5000/api/config/antennas/1/power \
  -H "Content-Type: application/json" \
  -d "25.0"

# Update antenna threshold
curl -X PATCH http://localhost:5000/api/config/antennas/1/threshold \
  -H "Content-Type: application/json" \
  -d "-55"
```

## Error Handling

All endpoints return standard HTTP status codes:

- `200 OK` - Success
- `400 Bad Request` - Invalid input
- `404 Not Found` - Resource not found (e.g., antenna port)
- `500 Internal Server Error` - Server error

Error response format:
```json
{
  "message": "Error description"
}
```

## Rate Limiting

Currently no rate limiting (add for production).

Recommended limits:
- Configuration updates: 10 req/min per IP
- Status queries: 60 req/min per IP
- Control operations: 20 req/min per IP
