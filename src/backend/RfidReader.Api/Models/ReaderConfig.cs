namespace RfidReader.Api.Models;

/// <summary>
/// Konfiguracja czytnika Zebra FX9600
/// </summary>
public class ReaderConfig
{
    /// <summary>
    /// Adres IP czytnika
    /// </summary>
    public string IpAddress { get; set; } = "192.168.1.100";

    /// <summary>
    /// Port czytnika (domyślnie 5084 dla LLRP)
    /// </summary>
    public int Port { get; set; } = 5084;

    /// <summary>
    /// Konfiguracja anten (max 4)
    /// </summary>
    public List<AntennaConfig> Antennas { get; set; } = new()
    {
        new AntennaConfig { Port = 1, Name = "Waga 1", Enabled = true, TransmitPower = 27.0, RssiThreshold = -60.0 },
        new AntennaConfig { Port = 2, Name = "Waga 2", Enabled = true, TransmitPower = 27.0, RssiThreshold = -60.0 },
        new AntennaConfig { Port = 3, Name = "Waga 3", Enabled = true, TransmitPower = 27.0, RssiThreshold = -60.0 }
    };

    /// <summary>
    /// Interwał raportowania (ms)
    /// </summary>
    public int ReportInterval { get; set; } = 1000;

    /// <summary>
    /// Tryb operacyjny: Simple, Inventory, Portal, Custom
    /// </summary>
    public string OperationMode { get; set; } = "Inventory";
}
