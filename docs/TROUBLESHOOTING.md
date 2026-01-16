# Troubleshooting - RFID System

## Problem: Odbicia fali RF - błędne odczyty

### Symptomy
- Tag z wagi 3 pojawia się na wadze 2
- Ten sam tag jest wykrywany przez wiele wag jednocześnie
- Słabe sygnały RSSI (-70 dBm i niżej) na "niewłaściwej" wadze

### Diagnoza

1. **Sprawdź wykres RSSI**
   - Czy tag ma wysokie RSSI na właściwej wadze (> -50 dBm)?
   - Czy ma niskie RSSI na innych wagach (< -65 dBm)?
   - Niskie RSSI = prawdopodobnie odbicie

2. **Sprawdź różnicę RSSI**
   - Jeśli różnica między wagami < 10 dBm = problem z montażem
   - Jeśli różnica > 15 dBm = OK, zwiększ progi

### Rozwiązania

#### 1. Zwiększ próg RSSI (najszybsze)

```
Przykład:
- Waga 1: próg -55 dBm
- Waga 2: próg -50 dBm (problematyczna)
- Waga 3: próg -55 dBm
```

Tylko mocne sygnały będą akceptowane.

#### 2. Zmniejsz moc nadawania

```
Zamiast: 27 dBm (domyślnie)
Ustaw: 22-25 dBm
```

Mniejszy zasięg = mniejsze odbicia.

#### 3. Zmień orientację anteny

- Skieruj antenę bardziej pionowo w dół
- Unikaj kierowania na inne wagi
- Użyj anten kierunkowych zamiast omnidirectional

#### 4. Dodaj ekranowanie fizyczne

- Umieść blachy metalowe między wagami
- Wysokość: min. 2m nad wagami
- Materiał: stal, aluminium

#### 5. Użyj różnych sesji RFID

```json
{
  "antennas": [
    { "port": 1, "session": "S1" },
    { "port": 2, "session": "S2" },
    { "port": 3, "session": "S3" }
  ]
}
```

Każda waga czyta w innej sesji.

## Problem: Brak połączenia z czytnikiem

### Symptomy
- Przycisk "Połącz" nie działa
- Error: "Connection timeout"
- Status: "Rozłączono"

### Diagnoza

```bash
# Test 1: Ping czytnika
ping 192.168.1.100

# Test 2: Sprawdź port
telnet 192.168.1.100 5084

# Test 3: Sprawdź sieć
ip route
ifconfig
```

### Rozwiązania

1. **Sprawdź adres IP w konfiguracji**
   - Backend: `appsettings.json`
   - Upewnij się że czytnik ma ten adres

2. **Sprawdź firewall**
   ```bash
   sudo ufw allow 5084/tcp
   sudo ufw reload
   ```

3. **Sprawdź czy LLRP jest włączony na czytniku**
   - Zaloguj się do web interface czytnika
   - Settings → LLRP → Enable

4. **Restartuj czytnik**
   - Odłącz zasilanie na 30 sekund
   - Podłącz ponownie

## Problem: Frontend nie łączy się z backendem

### Symptomy
- Pusty dashboard
- Console error: "net::ERR_CONNECTION_REFUSED"
- SignalR: "Failed to connect"

### Diagnoza

```bash
# Sprawdź czy backend działa
curl http://localhost:5000/api/reader/status

# Sprawdź logi backendu
dotnet run
# lub
sudo journalctl -u rfid-api -f
```

### Rozwiązania

1. **Sprawdź czy backend jest uruchomiony**
   ```bash
   netstat -an | grep 5000
   ```

2. **Sprawdź CORS w Program.cs**
   ```csharp
   app.UseCors("AllowReactApp");
   ```

3. **Sprawdź proxy w vite.config.ts**
   ```typescript
   server: {
     proxy: {
       '/api': 'http://localhost:5000'
     }
   }
   ```

4. **Rebuild frontendu**
   ```bash
   cd src/frontend/rfid-visualizer
   rm -rf node_modules dist
   npm install
   npm run dev
   ```

## Problem: Wolne odczyty / opóźnienia

### Symptomy
- Tagi pojawiają się z opóźnieniem > 2 sekundy
- UI się "zacina"
- Wykres RSSI nie aktualizuje się

### Diagnoza

```bash
# Sprawdź obciążenie CPU/RAM
top
htop

# Sprawdź ruch sieciowy
iftop
netstat -s
```

### Rozwiązania

1. **Ogranicz historię RSSI**
   ```typescript
   // W App.tsx, zmień z 100 na 50
   .slice(-50);
   ```

2. **Zwiększ interwał raportowania**
   ```json
   {
     "reportInterval": 2000  // było 1000
   }
   ```

3. **Zmniejsz populację tagów w sesji**
   ```csharp
   singulation.TagPopulation = 10; // było 30
   ```

4. **Użyj wydajniejszego serwera**
   - Minimum: 2 CPU cores, 4GB RAM
   - Rekomendowane: 4 CPU cores, 8GB RAM

## Problem: Tagi nie są wykrywane

### Symptomy
- "Brak odczytów" na wszystkich wagach
- Status: "Odczyt aktywny" ale counter = 0
- Tagi są w zasięgu ale nie są widoczne

### Diagnoza

1. **Sprawdź czy anteny są włączone**
   ```json
   { "enabled": true }
   ```

2. **Sprawdź moc nadawania**
   - Minimum: 20 dBm dla tagów na 2-3m
   - Zwiększ do 27-30 dBm

3. **Sprawdź czy tagi są kompatybilne**
   - FX9600 obsługuje: EPC Class 1 Gen 2 (ISO 18000-6C)
   - Sprawdź częstotliwość: 902-928 MHz (US/EU różne!)

### Rozwiązania

1. **Zwiększ moc wszystkich anten**
   ```
   Waga 1: 30 dBm
   Waga 2: 30 dBm
   Waga 3: 30 dBm
   ```

2. **Zmniejsz próg RSSI**
   ```
   Z: -50 dBm
   Na: -70 dBm
   ```

3. **Sprawdź orientację anten**
   - Antena powinna "widzieć" tag
   - Idealnie: antena prostopadła do tagu

4. **Test z pojedynczym tagiem**
   - Umieść tag 1m od anteny
   - Sprawdź czy jest wykrywany

## Problem: Zbyt wiele fałszywych odczytów

### Symptomy
- Dziesiątki/setki odczytów tego samego tagu na sekundę
- Counter rośnie bardzo szybko
- UI jest "zalane" tagami

### Rozwiązania

1. **Użyj sesji S1-S3 zamiast S0**
   ```
   S0 = ciągłe odczyty (dla szybkiego ruchu)
   S1-S3 = odczyty rzadsze (dla statycznych tagów)
   ```

2. **Dodaj debouncing w frontendzie**
   ```typescript
   // Ignoruj ten sam tag jeśli był < 1s temu
   if (lastSeenTime < Date.now() - 1000) {
     addTag(tag);
   }
   ```

3. **Zmniejsz TagPopulation**
   ```csharp
   singulation.TagPopulation = 5; // było 30
   ```

## Problem: SignalR rozłącza się

### Symptomy
- Console: "SignalR: Rozłączono"
- Brak real-time updates
- Trzeba odświeżyć stronę

### Rozwiązania

1. **Włącz automatic reconnect (już jest)**
   ```typescript
   .withAutomaticReconnect()
   ```

2. **Zwiększ timeout**
   ```typescript
   .withAutomaticReconnect([0, 2000, 5000, 10000])
   ```

3. **Sprawdź proxy/load balancer**
   - Nginx: zwiększ `proxy_read_timeout`
   - Dodaj WebSocket support

4. **Sprawdź firewall**
   - Upewnij się że WebSocket nie jest blokowany

## Logi i debugging

### Backend logs

```bash
# Development
dotnet run

# Production (systemd)
sudo journalctl -u rfid-api -f

# Docker
docker-compose logs -f backend
```

### Frontend logs

- Otwórz Console (F12)
- Zakładka "Console"
- Szukaj błędów (czerwone)

### Czytnik logs

- Zaloguj się do web interface: `http://192.168.1.100`
- System → Logs
- Pobierz diagnostic report

## Kontakt i wsparcie

1. **Dokumentacja Zebra**: https://www.zebra.com/fx9600
2. **Zebra Support**: https://www.zebra.com/us/en/support-contact.html
3. **Forum społeczności**: https://community.zebra.com/

## Checklist przed zgłoszeniem problemu

- [ ] Sprawdziłem wszystkie punkty w tym dokumencie
- [ ] Mam logi z backendu
- [ ] Mam screenshot błędu z frontendu (F12 Console)
- [ ] Sprawdziłem ping do czytnika
- [ ] Zrobiłem restart czytnika
- [ ] Próbowałem na innej przeglądarce
- [ ] Mam wersję firmware czytnika
- [ ] Mam model tagów RFID
