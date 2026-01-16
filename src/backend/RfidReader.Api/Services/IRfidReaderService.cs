using RfidReader.Api.Models;

namespace RfidReader.Api.Services;

/// <summary>
/// Interface serwisu do komunikacji z czytnikiem RFID Zebra FX9600
/// </summary>
public interface IRfidReaderService
{
    /// <summary>
    /// Rozpoczyna odczyt tagów RFID
    /// </summary>
    Task StartReading();

    /// <summary>
    /// Zatrzymuje odczyt tagów RFID
    /// </summary>
    Task StopReading();

    /// <summary>
    /// Pobiera aktualną konfigurację czytnika
    /// </summary>
    ReaderConfig GetConfiguration();

    /// <summary>
    /// Aktualizuje konfigurację czytnika
    /// </summary>
    Task<bool> UpdateConfiguration(ReaderConfig config);

    /// <summary>
    /// Aktualizuje konfigurację pojedynczej anteny
    /// </summary>
    Task<bool> UpdateAntennaConfig(int port, AntennaConfig config);

    /// <summary>
    /// Pobiera status czytnika
    /// </summary>
    ReaderStatus GetStatus();

    /// <summary>
    /// Próbuje połączyć się z czytnikiem
    /// </summary>
    Task<bool> Connect();

    /// <summary>
    /// Rozłącza się z czytnikiem
    /// </summary>
    Task Disconnect();

    /// <summary>
    /// Event wywoływany gdy odczytano tag
    /// </summary>
    event EventHandler<TagReadEvent>? TagRead;

    /// <summary>
    /// Event wywoływany gdy zmienił się status czytnika
    /// </summary>
    event EventHandler<ReaderStatus>? StatusChanged;
}
