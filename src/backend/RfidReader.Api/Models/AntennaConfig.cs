namespace RfidReader.Api.Models;

/// <summary>
/// Konfiguracja pojedynczej anteny/wagi
/// </summary>
public class AntennaConfig
{
    /// <summary>
    /// Numer portu anteny (1-4)
    /// </summary>
    public int Port { get; set; }

    /// <summary>
    /// Nazwa wagi/strefy
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Czy antena jest włączona
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Moc nadawania w dBm (0-33 dBm dla FX9600 z PoE+)
    /// </summary>
    public double TransmitPower { get; set; } = 27.0;

    /// <summary>
    /// Próg RSSI w dBm - tagi poniżej tego progu są odrzucane
    /// Typowo -70 do -40 dBm
    /// </summary>
    public double RssiThreshold { get; set; } = -60.0;

    /// <summary>
    /// Tryb sesji (S0, S1, S2, S3)
    /// </summary>
    public string Session { get; set; } = "S0";
}
