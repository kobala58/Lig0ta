using Microsoft.AspNetCore.SignalR;
using RfidReader.Api.Hubs;
using RfidReader.Api.Models;

namespace RfidReader.Api.Services;

/// <summary>
/// Serwis do komunikacji z czytnikiem RFID Zebra FX9600
///
/// UWAGA: Ta implementacja używa mock danych do testowania.
/// Aby używać prawdziwego czytnika, zainstaluj pakiet NuGet:
/// Install-Package Zebra.RFID3.SDK
///
/// I użyj implementacji ZebraRfidReaderService (patrz plik obok)
/// </summary>
public class RfidReaderService : IRfidReaderService
{
    private readonly ILogger<RfidReaderService> _logger;
    private readonly IHubContext<RfidHub> _hubContext;
    private ReaderConfig _config;
    private ReaderStatus _status;
    private CancellationTokenSource? _readingCts;
    private readonly Dictionary<string, int> _tagSeenCounts = new();
    private readonly Random _random = new();

    public event EventHandler<TagReadEvent>? TagRead;
    public event EventHandler<ReaderStatus>? StatusChanged;

    public RfidReaderService(
        ILogger<RfidReaderService> logger,
        IHubContext<RfidHub> hubContext)
    {
        _logger = logger;
        _hubContext = hubContext;
        _config = new ReaderConfig();
        _status = new ReaderStatus
        {
            IsConnected = false,
            IsReading = false,
            Model = "FX9600 (Mock)",
            FirmwareVersion = "3.10.30"
        };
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

        _readingCts = new CancellationTokenSource();
        _status.IsReading = true;
        UpdateStatus();

        _logger.LogInformation("Rozpoczęto odczyty RFID");

        // Symulacja odczytów w osobnym wątku
        _ = Task.Run(() => SimulateReading(_readingCts.Token), _readingCts.Token);
    }

    public async Task StopReading()
    {
        if (!_status.IsReading)
        {
            return;
        }

        _readingCts?.Cancel();
        _status.IsReading = false;
        UpdateStatus();

        _logger.LogInformation("Zatrzymano odczyty RFID");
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

        _logger.LogInformation(
            $"Antena {port} zaktualizowana: Moc={config.TransmitPower}dBm, Próg RSSI={config.RssiThreshold}dBm");

        return await Task.FromResult(true);
    }

    public ReaderStatus GetStatus()
    {
        return _status;
    }

    public async Task<bool> Connect()
    {
        _logger.LogInformation($"Łączenie z czytnikiem: {_config.IpAddress}:{_config.Port}");

        try
        {
            // MOCK: Symulacja połączenia
            await Task.Delay(500);

            _status.IsConnected = true;
            _status.ErrorMessage = null;
            UpdateStatus();

            _logger.LogInformation("Połączono z czytnikiem RFID");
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

        _status.IsConnected = false;
        UpdateStatus();

        _logger.LogInformation("Rozłączono z czytnikiem");
    }

    private void UpdateStatus()
    {
        StatusChanged?.Invoke(this, _status);
        _hubContext.Clients.All.SendAsync("ReaderStatus", _status);
    }

    /// <summary>
    /// Symulacja odczytów RFID - do testowania bez fizycznego czytnika
    /// W prawdziwej implementacji to będzie callback z Zebra SDK
    /// </summary>
    private async Task SimulateReading(CancellationToken ct)
    {
        var tagIds = new[]
        {
            "E2801170000002044D819B8C",
            "E2801170000002044D819B8D",
            "E2801170000002044D819B8E",
            "E2801170000002044D819B8F",
            "E2801170000002044D819B90"
        };

        while (!ct.IsCancellationRequested)
        {
            try
            {
                // Symuluj odczyt losowego tagu na losowej aktywnej antenie
                var activeAntennas = _config.Antennas.Where(a => a.Enabled).ToList();
                if (!activeAntennas.Any())
                {
                    await Task.Delay(1000, ct);
                    continue;
                }

                var antenna = activeAntennas[_random.Next(activeAntennas.Count)];
                var tagId = tagIds[_random.Next(tagIds.Length)];

                // Symuluj RSSI - im niższa moc anteny, tym słabszy sygnał
                // Typowo RSSI jest od -80 do -20 dBm
                var baseRssi = -70.0;
                var powerAdjustment = (antenna.TransmitPower - 27.0) * 0.8; // każdy dBm mocy ~0.8 dBm RSSI
                var randomVariation = (_random.NextDouble() - 0.5) * 10; // +/- 5 dBm losowości
                var rssi = baseRssi + powerAdjustment + randomVariation;

                // Symulacja "odbicia" - czasami tag z wagi 3 może być słabo widoczny na wadze 2
                if (_random.NextDouble() < 0.1) // 10% szansa na odbicie
                {
                    rssi -= 15; // sygnał odbity jest znacznie słabszy
                }

                if (!_tagSeenCounts.ContainsKey(tagId))
                {
                    _tagSeenCounts[tagId] = 0;
                }
                _tagSeenCounts[tagId]++;

                var tagRead = new TagReadEvent
                {
                    TagId = tagId,
                    AntennaPort = antenna.Port,
                    Rssi = Math.Round(rssi, 1),
                    Phase = _random.NextDouble() * 360,
                    Channel = _random.Next(902, 928),
                    SeenCount = _tagSeenCounts[tagId],
                    Timestamp = DateTime.UtcNow,
                    IsAboveThreshold = rssi >= antenna.RssiThreshold,
                    ScaleName = antenna.Name
                };

                // Aktualizuj statystyki
                _status.TotalTagsRead++;
                _status.UniqueTagsRead = _tagSeenCounts.Count;
                _status.LastReadTime = DateTime.UtcNow;

                // Emit event
                TagRead?.Invoke(this, tagRead);

                // Wyślij przez SignalR
                await _hubContext.Clients.All.SendAsync("TagRead", tagRead, ct);

                // Losowy interwał między odczytami (symulacja rzeczywistego ruchu)
                await Task.Delay(_random.Next(200, 1000), ct);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas odczytu tagów");
                await Task.Delay(1000, ct);
            }
        }
    }
}
