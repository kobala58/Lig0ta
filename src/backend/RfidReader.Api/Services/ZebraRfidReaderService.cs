using Microsoft.AspNetCore.SignalR;
using RfidReader.Api.Hubs;
using RfidReader.Api.Models;

/*
 * PRAWDZIWA IMPLEMENTACJA DLA ZEBRA FX9600
 *
 * Aby użyć tej implementacji:
 * 1. Zainstaluj pakiet NuGet: Install-Package Zebra.RFID3.SDK
 * 2. Dodaj using Symbol.RFID3;
 * 3. W Program.cs zmień rejestrację na:
 *    builder.Services.AddSingleton<IRfidReaderService, ZebraRfidReaderService>();
 *
 * UWAGA: Kod poniżej jest przygotowany do kompilacji po zainstalowaniu SDK.
 * Obecnie jest zakomentowany, aby projekt się budował bez SDK.
 */

namespace RfidReader.Api.Services;

/*
// Uncomment after installing Zebra.RFID3.SDK NuGet package
using Symbol.RFID3;

public class ZebraRfidReaderService : IRfidReaderService
{
    private readonly ILogger<ZebraRfidReaderService> _logger;
    private readonly IHubContext<RfidHub> _hubContext;
    private ReaderConfig _config;
    private ReaderStatus _status;
    private RFIDReader? _reader;
    private readonly Dictionary<string, int> _tagSeenCounts = new();

    public event EventHandler<TagReadEvent>? TagRead;
    public event EventHandler<ReaderStatus>? StatusChanged;

    public ZebraRfidReaderService(
        ILogger<ZebraRfidReaderService> logger,
        IHubContext<RfidHub> hubContext)
    {
        _logger = logger;
        _hubContext = hubContext;
        _config = new ReaderConfig();
        _status = new ReaderStatus
        {
            IsConnected = false,
            IsReading = false,
            Model = "FX9600"
        };
    }

    public async Task<bool> Connect()
    {
        _logger.LogInformation($"Łączenie z czytnikiem: {_config.IpAddress}:{_config.Port}");

        try
        {
            // Utwórz instancję czytnika
            _reader = new RFIDReader(_config.IpAddress, _config.Port, 0);

            // Połącz się z czytnikiem
            _reader.Connect();

            // Zarejestruj event handlery
            _reader.Events.ReadNotify += OnReadNotify;
            _reader.Events.StatusNotify += OnStatusNotify;

            // Pobierz informacje o czytniku
            var readerInfo = _reader.ReaderCapabilities.GeneralCapabilities;
            _status.Model = readerInfo.ModelName;
            _status.FirmwareVersion = readerInfo.FirmwareVersion;

            // Konfiguruj czytnik
            await ConfigureReader();

            _status.IsConnected = true;
            _status.ErrorMessage = null;
            UpdateStatus();

            _logger.LogInformation($"Połączono z czytnikiem: {_status.Model} v{_status.FirmwareVersion}");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Błąd połączenia z czytnikiem");
            _status.IsConnected = false;
            _status.ErrorMessage = ex.Message;
            UpdateStatus();
            return false;
        }
    }

    public async Task Disconnect()
    {
        _logger.LogInformation("Rozłączanie z czytnikiem");

        if (_status.IsReading)
        {
            await StopReading();
        }

        if (_reader != null && _reader.IsConnected)
        {
            _reader.Events.ReadNotify -= OnReadNotify;
            _reader.Events.StatusNotify -= OnStatusNotify;
            _reader.Disconnect();
        }

        _status.IsConnected = false;
        UpdateStatus();

        _logger.LogInformation("Rozłączono z czytnikiem");
    }

    public async Task StartReading()
    {
        if (_status.IsReading)
        {
            _logger.LogWarning("Czytnik już wykonuje odczyty");
            return;
        }

        if (!_status.IsConnected)
        {
            await Connect();
        }

        if (_reader == null || !_reader.IsConnected)
        {
            throw new InvalidOperationException("Czytnik nie jest podłączony");
        }

        try
        {
            // Rozpocznij odczyty tagów
            _reader.Actions.Inventory.Start();

            _status.IsReading = true;
            UpdateStatus();

            _logger.LogInformation("Rozpoczęto odczyty RFID");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Błąd podczas rozpoczynania odczytów");
            _status.ErrorMessage = ex.Message;
            UpdateStatus();
            throw;
        }
    }

    public async Task StopReading()
    {
        if (!_status.IsReading || _reader == null)
        {
            return;
        }

        try
        {
            _reader.Actions.Inventory.Stop();
            _status.IsReading = false;
            UpdateStatus();

            _logger.LogInformation("Zatrzymano odczyty RFID");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Błąd podczas zatrzymywania odczytów");
        }

        await Task.CompletedTask;
    }

    public ReaderConfig GetConfiguration()
    {
        return _config;
    }

    public async Task<bool> UpdateConfiguration(ReaderConfig config)
    {
        _logger.LogInformation("Aktualizacja konfiguracji czytnika");

        var wasReading = _status.IsReading;
        if (wasReading)
        {
            await StopReading();
        }

        _config = config;

        if (_reader != null && _reader.IsConnected)
        {
            await ConfigureReader();
        }

        if (wasReading)
        {
            await StartReading();
        }

        return true;
    }

    public async Task<bool> UpdateAntennaConfig(int port, AntennaConfig config)
    {
        _logger.LogInformation($"Aktualizacja konfiguracji anteny {port}");

        var antenna = _config.Antennas.FirstOrDefault(a => a.Port == port);
        if (antenna == null)
        {
            _logger.LogWarning($"Nie znaleziono anteny o porcie {port}");
            return false;
        }

        antenna.Enabled = config.Enabled;
        antenna.TransmitPower = config.TransmitPower;
        antenna.RssiThreshold = config.RssiThreshold;
        antenna.Session = config.Session;
        antenna.Name = config.Name;

        // Zastosuj konfigurację do czytnika
        if (_reader != null && _reader.IsConnected)
        {
            try
            {
                // Pobierz aktualną konfigurację RF anteny
                var antennaRfConfig = _reader.Config.Antennas.GetAntennaRfConfig((ushort)port);

                // Ustaw moc nadawania
                // TransmitPowerIndex to indeks z tablicy dostępnych mocy
                // Znajdź najbliższy indeks dla żądanej mocy
                var powerLevels = _reader.ReaderCapabilities.TransmitPowerLevelValues;
                var targetPower = (ushort)(config.TransmitPower * 10); // dBm * 10
                var closestIndex = FindClosestPowerIndex(powerLevels, targetPower);
                antennaRfConfig.TransmitPowerIndex = (ushort)closestIndex;

                // Ustaw konfigurację
                _reader.Config.Antennas.SetAntennaRfConfig((ushort)port, antennaRfConfig);

                _logger.LogInformation(
                    $"Antena {port} zaktualizowana: Moc={config.TransmitPower}dBm (index={closestIndex}), Próg RSSI={config.RssiThreshold}dBm");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Błąd aktualizacji konfiguracji anteny {port}");
                return false;
            }
        }

        return await Task.FromResult(true);
    }

    public ReaderStatus GetStatus()
    {
        return _status;
    }

    private async Task ConfigureReader()
    {
        if (_reader == null || !_reader.IsConnected)
        {
            return;
        }

        try
        {
            // Konfiguruj pola danych tagów do raportowania
            var tagStorageSettings = _reader.Config.TagStorageSettings;
            tagStorageSettings.TagFields.Clear();
            tagStorageSettings.TagFields.Add(TAG_FIELD.PEAK_RSSI);      // Siła sygnału
            tagStorageSettings.TagFields.Add(TAG_FIELD.PHASE_INFO);     // Faza
            tagStorageSettings.TagFields.Add(TAG_FIELD.CHANNEL_INDEX);  // Kanał
            tagStorageSettings.TagFields.Add(TAG_FIELD.PC);             // Protocol Control
            tagStorageSettings.TagFields.Add(TAG_FIELD.ANTENNA_PORT);   // Port anteny
            _reader.Config.TagStorageSettings = tagStorageSettings;

            // Konfiguruj raportowanie
            var reportConfig = _reader.Config.EventHandlers.TagEventReportInfo;
            reportConfig.IncludeAntennaInfo = true;
            reportConfig.IncludeChannelInfo = true;
            reportConfig.IncludePhaseInfo = true;
            reportConfig.IncludePeakRSSI = true;
            _reader.Config.EventHandlers.TagEventReportInfo = reportConfig;

            // Konfiguruj anteny
            foreach (var antennaConfig in _config.Antennas)
            {
                if (!antennaConfig.Enabled)
                {
                    continue;
                }

                var antennaRfConfig = _reader.Config.Antennas.GetAntennaRfConfig((ushort)antennaConfig.Port);

                // Ustaw moc nadawania
                var powerLevels = _reader.ReaderCapabilities.TransmitPowerLevelValues;
                var targetPower = (ushort)(antennaConfig.TransmitPower * 10);
                var closestIndex = FindClosestPowerIndex(powerLevels, targetPower);
                antennaRfConfig.TransmitPowerIndex = (ushort)closestIndex;

                // Ustaw tryb RF (link profile)
                antennaRfConfig.SetrfModeTableIndex(0); // Domyślny profil

                // Ustaw TARI (Type A Reference Interval)
                antennaRfConfig.Tari = 0; // Auto

                _reader.Config.Antennas.SetAntennaRfConfig((ushort)antennaConfig.Port, antennaRfConfig);

                _logger.LogInformation(
                    $"Skonfigurowano antenę {antennaConfig.Port}: {antennaConfig.Name}, Moc={antennaConfig.TransmitPower}dBm, Próg={antennaConfig.RssiThreshold}dBm");
            }

            // Konfiguruj singulation (strategia czytania tagów)
            var singulation = _reader.Config.Antennas.SingulationControl;
            singulation.Session = SESSION.SESSION_S0; // Można zmienić na S1, S2, S3
            singulation.TagPopulation = 30; // Szacowana liczba tagów w polu
            _reader.Config.Antennas.SingulationControl = singulation;

            _logger.LogInformation("Czytnik skonfigurowany pomyślnie");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Błąd konfiguracji czytnika");
            throw;
        }

        await Task.CompletedTask;
    }

    private int FindClosestPowerIndex(ushort[] powerLevels, ushort targetPower)
    {
        int closestIndex = 0;
        int minDiff = int.MaxValue;

        for (int i = 0; i < powerLevels.Length; i++)
        {
            int diff = Math.Abs(powerLevels[i] - targetPower);
            if (diff < minDiff)
            {
                minDiff = diff;
                closestIndex = i;
            }
        }

        return closestIndex;
    }

    private void OnReadNotify(object sender, Events.ReadEventArgs e)
    {
        try
        {
            var tags = _reader?.Actions.GetReadTags(100); // Pobierz max 100 tagów
            if (tags == null || tags.Length == 0)
            {
                return;
            }

            foreach (var tag in tags)
            {
                var antennaPort = (int)tag.AntennaID;
                var antenna = _config.Antennas.FirstOrDefault(a => a.Port == antennaPort);

                if (antenna == null || !antenna.Enabled)
                {
                    continue;
                }

                // Pobierz RSSI (w jednostkach 0.1 dBm)
                var rssi = tag.PeakRSSI / 10.0;

                // Filtruj na podstawie progu RSSI
                var isAboveThreshold = rssi >= antenna.RssiThreshold;

                var tagId = tag.TagID;
                if (!_tagSeenCounts.ContainsKey(tagId))
                {
                    _tagSeenCounts[tagId] = 0;
                }
                _tagSeenCounts[tagId]++;

                var tagRead = new TagReadEvent
                {
                    TagId = tagId,
                    AntennaPort = antennaPort,
                    Rssi = Math.Round(rssi, 1),
                    Phase = tag.PhaseInfo,
                    Channel = tag.ChannelIndex,
                    SeenCount = _tagSeenCounts[tagId],
                    Timestamp = DateTime.UtcNow,
                    IsAboveThreshold = isAboveThreshold,
                    ScaleName = antenna.Name
                };

                // Aktualizuj statystyki
                _status.TotalTagsRead++;
                _status.UniqueTagsRead = _tagSeenCounts.Count;
                _status.LastReadTime = DateTime.UtcNow;

                // Emit event
                TagRead?.Invoke(this, tagRead);

                // Wyślij przez SignalR (fire and forget)
                _ = _hubContext.Clients.All.SendAsync("TagRead", tagRead);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Błąd przetwarzania odczytów tagów");
        }
    }

    private void OnStatusNotify(object sender, Events.StatusEventArgs e)
    {
        _logger.LogInformation($"Status czytnika: {e.StatusEventData.StatusEventType}");

        if (e.StatusEventData.StatusEventType == STATUS_EVENT_TYPE.DISCONNECTION_EVENT)
        {
            _status.IsConnected = false;
            _status.IsReading = false;
            _status.ErrorMessage = "Czytnik rozłączony";
            UpdateStatus();
        }
    }

    private void UpdateStatus()
    {
        StatusChanged?.Invoke(this, _status);
        _ = _hubContext.Clients.All.SendAsync("ReaderStatus", _status);
    }
}
*/

// Dummy class to prevent compilation errors when SDK is not installed
// Remove this when using the real implementation
public class ZebraRfidReaderService
{
    public ZebraRfidReaderService()
    {
        throw new NotImplementedException(
            "To use ZebraRfidReaderService, install Zebra.RFID3.SDK NuGet package and uncomment the code above.");
    }
}
