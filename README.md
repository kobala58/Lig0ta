# RFID Zebra FX9600 - System Wizualizacji Wag

System do odczytu tagów RFID za pomocą czytnika Zebra FX9600 z wizualizacją odczytów i kontrolą progów detekcji dla 3 wag najazdowych.

## 📋 Problem

System monitoruje 3 wagi najazdowe z czytnikami RFID. Głównym problemem są **odbicia fali RF od naczep tirów**, które mogą powodować błędne odczyty - np. tag z wagi 3 może być wykryty jako waga 2.

## ✨ Rozwiązanie

- **Kontrola mocy nadawania** per antena (0-33 dBm) - pozwala zmniejszyć zasięg i ryzyko odbić
- **Progi RSSI** - filtrowanie słabych sygnałów (odbić) dla każdej wagi osobno
- **Real-time wizualizacja** siły sygnału dla każdej wagi
- **Historia RSSI** - wykresy do analizy trendów i optymalizacji ustawień

## 🏗️ Architektura

### Backend
- **ASP.NET Core 8 WebAPI**
- **SignalR** - real-time komunikacja
- **Zebra RFID3 SDK** - komunikacja z czytnikiem FX9600
- Obsługa 3 anten (po jednej dla każdej wagi)

### Frontend
- **React 18 + TypeScript**
- **Vite** - build tool
- **TailwindCSS** - stylowanie
- **Recharts** - wykresy RSSI
- **SignalR Client** - real-time updates

## 📦 Struktura projektu

```
Lig0ta/
├── src/
│   ├── backend/
│   │   └── RfidReader.Api/          # ASP.NET Core WebAPI
│   │       ├── Controllers/          # API endpoints
│   │       ├── Models/              # Modele danych
│   │       ├── Services/            # Logika biznesowa
│   │       ├── Hubs/                # SignalR Hub
│   │       └── Program.cs           # Entry point
│   └── frontend/
│       └── rfid-visualizer/         # React app
│           ├── src/
│           │   ├── components/      # Komponenty React
│           │   ├── services/        # API & SignalR clients
│           │   └── types.ts         # TypeScript types
│           └── package.json
├── docs/                            # Dokumentacja
└── README.md
```

## 🚀 Instalacja i uruchomienie

### Wymagania

- **.NET 8 SDK** - https://dotnet.microsoft.com/download
- **Node.js 18+** - https://nodejs.org/
- **Zebra FX9600** - czytnik RFID (opcjonalnie, system działa w trybie mock bez czytnika)

### Backend

1. Przejdź do katalogu backendu:
```bash
cd src/backend/RfidReader.Api
```

2. Zainstaluj zależności:
```bash
dotnet restore
```

3. **(Opcjonalne)** Dla prawdziwego czytnika zainstaluj Zebra SDK:
```bash
dotnet add package Zebra.RFID3.SDK
```
I w `Program.cs` zmień:
```csharp
// Z:
builder.Services.AddSingleton<IRfidReaderService, RfidReaderService>();

// Na:
builder.Services.AddSingleton<IRfidReaderService, ZebraRfidReaderService>();
```

4. Skonfiguruj adres IP czytnika w `appsettings.json`:
```json
{
  "RfidReader": {
    "IpAddress": "192.168.1.100",  // Adres IP Twojego FX9600
    "Port": 5084
  }
}
```

5. Uruchom backend:
```bash
dotnet run
```

Backend będzie dostępny na: `http://localhost:5000`
- Swagger UI: `http://localhost:5000/swagger`
- SignalR Hub: `http://localhost:5000/rfidHub`

### Frontend

1. Przejdź do katalogu frontendu:
```bash
cd src/frontend/rfid-visualizer
```

2. Zainstaluj zależności:
```bash
npm install
```

3. Uruchom frontend:
```bash
npm run dev
```

Frontend będzie dostępny na: `http://localhost:5173`

## 🎮 Użytkowanie

### 1. Połączenie z czytnikiem

- Kliknij przycisk **"Połącz"** w górnym pasku
- System połączy się z czytnikiem Zebra FX9600 (lub użyje trybu mock)

### 2. Rozpoczęcie odczytów

- Kliknij **"Rozpocznij odczyty"**
- Tagi RFID będą pojawiać się w kartach wag w czasie rzeczywistym

### 3. Konfiguracja wag

Dla każdej wagi możesz dostosować:

**Moc nadawania (0-33 dBm)**
- Wyższa moc = większy zasięg, ale większe ryzyko odbić
- Niższa moc = mniejszy zasięg, mniejsze ryzyko fałszywych odczytów
- Rekomendacja: Zacznij od 27 dBm i zmniejszaj jeśli występują odbicia

**Próg RSSI (-80 do -20 dBm)**
- Tylko tagi z RSSI powyżej progu są uznawane za prawidłowe
- Wyższy próg (np. -40 dBm) = tylko mocne sygnały (bezpieczniejsze)
- Niższy próg (np. -70 dBm) = wszystkie sygnały, w tym słabe
- Rekomendacja: Zacznij od -60 dBm i dostosuj na podstawie wykresów

### 4. Analiza wykresów RSSI

- Wykres pokazuje historię RSSI dla wszystkich 3 wag
- Linie przerywane to progi RSSI
- Obserwuj czy są tagi z wagi 3 pojawiające się na wadze 2 (odbicia)
- Jeśli tak, zwiększ próg RSSI lub zmniejsz moc dla problematycznej wagi

## 📊 API Endpoints

### Reader Control

- `GET /api/reader/status` - Status czytnika
- `POST /api/reader/connect` - Połącz z czytnikiem
- `POST /api/reader/disconnect` - Rozłącz
- `POST /api/reader/start` - Rozpocznij odczyty
- `POST /api/reader/stop` - Zatrzymaj odczyty

### Configuration

- `GET /api/config` - Pobierz konfigurację
- `PUT /api/config` - Aktualizuj konfigurację
- `GET /api/config/antennas` - Lista anten
- `GET /api/config/antennas/{port}` - Konfiguracja anteny
- `PUT /api/config/antennas/{port}` - Aktualizuj antenę
- `PATCH /api/config/antennas/{port}/power` - Zmień moc
- `PATCH /api/config/antennas/{port}/threshold` - Zmień próg RSSI

### SignalR Events

Frontend automatycznie odbiera eventy:
- `TagRead` - Nowy odczyt tagu
- `ReaderStatus` - Zmiana statusu czytnika

## 🔧 Konfiguracja czytnika Zebra FX9600

### Wymagania sprzętowe

- **Zebra FX9600** z firmware v3.10.30 lub nowszym
- **Zasilanie**: PoE+ (802.3at) dla pełnej mocy 33 dBm
- **Anteny**: 3 anteny (po jednej dla każdej wagi)
- **Sieć**: Czytnik podłączony do tej samej sieci co serwer

### Konfiguracja sieciowa

1. Ustaw statyczny adres IP czytnika (np. 192.168.1.100)
2. Włącz protokół LLRP na porcie 5084
3. Sprawdź połączenie: `ping 192.168.1.100`

### Montaż anten

- Umieść anteny bezpośrednio nad/pod wagami
- Zachowaj minimum 1m odległości między antenami
- Kieruj anteny w dół (na tagi na pojazdach)
- Unikaj obiektów metalowych w pobliżu anten

## 🐛 Troubleshooting

### Backend nie startuje

```bash
# Sprawdź czy port 5000 nie jest zajęty
netstat -an | grep 5000

# Uruchom na innym porcie
dotnet run --urls "http://localhost:5001"
```

### Frontend nie łączy się z backendem

1. Sprawdź czy backend działa: `http://localhost:5000/swagger`
2. Sprawdź proxy w `vite.config.ts` - adres musi być poprawny
3. Sprawdź konsolę przeglądarki (F12) pod kątem błędów CORS

### Nie ma połączenia z czytnikiem

1. Sprawdź ping: `ping 192.168.1.100`
2. Sprawdź firewall - port 5084 musi być otwarty
3. Sprawdź czy czytnik ma włączony LLRP
4. Jeśli używasz VPN, wyłącz go

### Odbicia fali - tag z wagi 3 widoczny na wadze 2

**Rozwiązania:**

1. **Zmniejsz moc anteny wagi 2** (np. z 27 dBm do 23 dBm)
2. **Zwiększ próg RSSI wagi 2** (np. z -60 dBm do -50 dBm)
3. **Zmień orientację anteny** - skieruj bardziej pionowo w dół
4. **Dodaj ekranowanie** - użyj blach metalowych między wagami
5. **Użyj sesji S1-S3** zamiast S0 dla lepszej separacji

## 📝 Tryb deweloperski (Mock)

Domyślnie system działa w trybie mock (bez fizycznego czytnika) do testowania:

- Generuje losowe tagi RFID
- Symuluje realistyczne wartości RSSI (-40 do -80 dBm)
- Symuluje odbicia (10% szans na słaby sygnał)
- Idealny do testowania UI i konfiguracji

## 🔐 Bezpieczeństwo

⚠️ **WAŻNE dla produkcji:**

- Dodaj autentykację do API (JWT, OAuth2)
- Ogranicz CORS do konkretnych domen
- Użyj HTTPS zamiast HTTP
- Dodaj rate limiting
- Zabezpiecz SignalR Hub (autoryzacja)

## 📚 Dokumentacja Zebra

- [FX9600 Integration Guide](https://www.zebra.com/content/dam/zebra_new_ia/en-us/manuals/rfid/fx9600-ig-en.pdf)
- [RFID SDK for .NET](https://www.zebra.com/us/en/support-downloads/software/rfid-software/host-rfid-sdk-for-net.html)
- [IoT Connector Documentation](https://zebradevs.github.io/rfid-ziotc-docs/)

## 🤝 Wsparcie

W razie problemów:
1. Sprawdź logi backendu (konsola)
2. Sprawdź konsolę przeglądarki (F12)
3. Sprawdź dokumentację Zebra FX9600
4. Sprawdź przykłady w `/docs`

## 📄 Licencja

MIT License - możesz swobodnie używać, modyfikować i dystrybuować.

---

**Autor:** Claude
**Wersja:** 1.0.0
**Data:** 2026-01-16
