namespace RfidReader.Api.Models;

/// <summary>
/// Status czytnika RFID
/// </summary>
public class ReaderStatus
{
    /// <summary>
    /// Czy czytnik jest podłączony
    /// </summary>
    public bool IsConnected { get; set; }

    /// <summary>
    /// Czy czytnik wykonuje odczyty
    /// </summary>
    public bool IsReading { get; set; }

    /// <summary>
    /// Całkowita liczba odczytanych tagów
    /// </summary>
    public int TotalTagsRead { get; set; }

    /// <summary>
    /// Liczba unikalnych tagów
    /// </summary>
    public int UniqueTagsRead { get; set; }

    /// <summary>
    /// Czas ostatniego odczytu
    /// </summary>
    public DateTime? LastReadTime { get; set; }

    /// <summary>
    /// Wersja firmware czytnika
    /// </summary>
    public string? FirmwareVersion { get; set; }

    /// <summary>
    /// Model czytnika
    /// </summary>
    public string? Model { get; set; }

    /// <summary>
    /// Komunikat błędu (jeśli wystąpił)
    /// </summary>
    public string? ErrorMessage { get; set; }
}
