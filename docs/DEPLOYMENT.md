# Deployment Guide - RFID System

## Deployment do produkcji

### 1. Backend (.NET)

#### Publikacja aplikacji

```bash
cd src/backend/RfidReader.Api
dotnet publish -c Release -o ./publish
```

#### Uruchomienie jako serwis (Linux)

Stwórz plik `/etc/systemd/system/rfid-api.service`:

```ini
[Unit]
Description=RFID Reader API
After=network.target

[Service]
Type=notify
WorkingDirectory=/opt/rfid-reader
ExecStart=/usr/bin/dotnet /opt/rfid-reader/RfidReader.Api.dll
Restart=always
RestartSec=10
KillSignal=SIGINT
SyslogIdentifier=rfid-api
User=www-data
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=ASPNETCORE_URLS=http://0.0.0.0:5000

[Install]
WantedBy=multi-user.target
```

Uruchom serwis:

```bash
sudo systemctl daemon-reload
sudo systemctl enable rfid-api
sudo systemctl start rfid-api
sudo systemctl status rfid-api
```

#### Konfiguracja Nginx (reverse proxy)

```nginx
server {
    listen 80;
    server_name rfid.example.com;

    location / {
        proxy_pass http://localhost:5000;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }

    # SignalR WebSocket support
    location /rfidHub {
        proxy_pass http://localhost:5000/rfidHub;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection "upgrade";
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
    }
}
```

### 2. Frontend (React)

#### Build produkcyjny

```bash
cd src/frontend/rfid-visualizer
npm run build
```

Pliki będą w katalogu `dist/`.

#### Deployment statyczny (Nginx)

```nginx
server {
    listen 80;
    server_name rfid-ui.example.com;
    root /var/www/rfid-visualizer;
    index index.html;

    location / {
        try_files $uri $uri/ /index.html;
    }

    # API proxy
    location /api {
        proxy_pass http://localhost:5000/api;
    }

    # SignalR proxy
    location /rfidHub {
        proxy_pass http://localhost:5000/rfidHub;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection "upgrade";
    }
}
```

### 3. Docker (opcjonalne)

#### Backend Dockerfile

`src/backend/Dockerfile`:

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["RfidReader.Api/RfidReader.Api.csproj", "RfidReader.Api/"]
RUN dotnet restore "RfidReader.Api/RfidReader.Api.csproj"
COPY . .
WORKDIR "/src/RfidReader.Api"
RUN dotnet build "RfidReader.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "RfidReader.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "RfidReader.Api.dll"]
```

#### Frontend Dockerfile

`src/frontend/Dockerfile`:

```dockerfile
FROM node:18-alpine AS build
WORKDIR /app
COPY package*.json ./
RUN npm ci
COPY . .
RUN npm run build

FROM nginx:alpine
COPY --from=build /app/dist /usr/share/nginx/html
COPY nginx.conf /etc/nginx/nginx.conf
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
```

#### Docker Compose

`docker-compose.yml`:

```yaml
version: '3.8'

services:
  backend:
    build:
      context: ./src/backend
      dockerfile: Dockerfile
    ports:
      - "5000:80"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - RfidReader__IpAddress=192.168.1.100
    restart: unless-stopped

  frontend:
    build:
      context: ./src/frontend/rfid-visualizer
      dockerfile: Dockerfile
    ports:
      - "80:80"
    depends_on:
      - backend
    restart: unless-stopped
```

Uruchom:

```bash
docker-compose up -d
```

## Konfiguracja produkcyjna

### appsettings.Production.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "RfidReader": {
    "IpAddress": "192.168.1.100",
    "Port": 5084,
    "ReportInterval": 1000
  }
}
```

### HTTPS (certyfikat SSL)

```bash
# Certbot (Let's Encrypt)
sudo apt install certbot python3-certbot-nginx
sudo certbot --nginx -d rfid.example.com
```

## Monitoring

### Logi

```bash
# Systemd logs
sudo journalctl -u rfid-api -f

# Docker logs
docker-compose logs -f backend
```

### Health Check

Dodaj endpoint w `Program.cs`:

```csharp
app.MapHealthChecks("/health");
```

## Bezpieczeństwo

1. **Firewall**
```bash
sudo ufw allow 80/tcp
sudo ufw allow 443/tcp
sudo ufw allow 5084/tcp  # tylko dla czytnika RFID
sudo ufw enable
```

2. **Autentykacja** - dodaj JWT do API
3. **CORS** - ogranicz do konkretnej domeny
4. **Rate limiting** - zapobiegaj nadużyciom

## Backup

```bash
# Konfiguracja
tar -czf backup-$(date +%Y%m%d).tar.gz /opt/rfid-reader/appsettings.json

# Baza danych (jeśli jest)
# pg_dump rfid_db > backup-$(date +%Y%m%d).sql
```
