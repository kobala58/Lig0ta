namespace RfidReader.Api.Models;

/// <summary>
/// Reprezentuje pojedynczy odczyt tagu RFID
/// </summary>
public class TagReadEvent
{
    /// <summary>
    /// ID tagu (EPC - Electronic Product Code)
    /// </summary>
    public string TagId { get; set; } = string.Empty;

    /// <summary>
    /// Numer anteny/wagi (1, 2, 3)
    /// </summary>
    public int AntennaPort { get; set; }

    /// <summary>
    /// Siła sygnału w dBm (Received Signal Strength Indicator)
    /// Typowo od -80 do -20 dBm
    /// </summary>
    public double Rssi { get; set; }

    /// <summary>
    /// Faza sygnału RF
    /// </summary>
    public double? Phase { get; set; }

    /// <summary>
    /// Kanał radiowy użyty do odczytu
    /// </summary>
    public int? Channel { get; set; }

    /// <summary>
    /// Liczba odczytów tego tagu w bieżącej sesji
    /// </summary>
    public int SeenCount { get; set; }

    /// <summary>
    /// Timestamp odczytu
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Czy odczyt przekroczył próg RSSI dla tej anteny
    /// </summary>
    public bool IsAboveThreshold { get; set; }

    /// <summary>
    /// Nazwa wagi/strefy
    /// </summary>
    public string? ScaleName { get; set; }
}
