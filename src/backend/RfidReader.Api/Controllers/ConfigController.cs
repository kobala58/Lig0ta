using Microsoft.AspNetCore.Mvc;
using RfidReader.Api.Models;
using RfidReader.Api.Services;

namespace RfidReader.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConfigController : ControllerBase
{
    private readonly IRfidReaderService _readerService;
    private readonly ILogger<ConfigController> _logger;

    public ConfigController(
        IRfidReaderService readerService,
        ILogger<ConfigController> logger)
    {
        _readerService = readerService;
        _logger = logger;
    }

    /// <summary>
    /// Pobiera pełną konfigurację czytnika
    /// </summary>
    [HttpGet]
    public ActionResult<ReaderConfig> GetConfiguration()
    {
        var config = _readerService.GetConfiguration();
        return Ok(config);
    }

    /// <summary>
    /// Aktualizuje pełną konfigurację czytnika
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> UpdateConfiguration([FromBody] ReaderConfig config)
    {
        _logger.LogInformation("API: Aktualizacja konfiguracji czytnika");

        var success = await _readerService.UpdateConfiguration(config);
        if (success)
        {
            return Ok(new { message = "Konfiguracja zaktualizowana" });
        }

        return StatusCode(500, new { message = "Nie udało się zaktualizować konfiguracji" });
    }

    /// <summary>
    /// Pobiera konfigurację wszystkich anten
    /// </summary>
    [HttpGet("antennas")]
    public ActionResult<List<AntennaConfig>> GetAntennas()
    {
        var config = _readerService.GetConfiguration();
        return Ok(config.Antennas);
    }

    /// <summary>
    /// Pobiera konfigurację pojedynczej anteny
    /// </summary>
    [HttpGet("antennas/{port}")]
    public ActionResult<AntennaConfig> GetAntenna(int port)
    {
        var config = _readerService.GetConfiguration();
        var antenna = config.Antennas.FirstOrDefault(a => a.Port == port);

        if (antenna == null)
        {
            return NotFound(new { message = $"Nie znaleziono anteny o porcie {port}" });
        }

        return Ok(antenna);
    }

    /// <summary>
    /// Aktualizuje konfigurację pojedynczej anteny (wagi)
    /// </summary>
    [HttpPut("antennas/{port}")]
    public async Task<IActionResult> UpdateAntenna(int port, [FromBody] AntennaConfig config)
    {
        _logger.LogInformation($"API: Aktualizacja konfiguracji anteny {port}");

        var success = await _readerService.UpdateAntennaConfig(port, config);
        if (success)
        {
            return Ok(new { message = $"Antena {port} zaktualizowana" });
        }

        return NotFound(new { message = $"Nie znaleziono anteny o porcie {port}" });
    }

    /// <summary>
    /// Aktualizuje tylko moc nadawania anteny
    /// </summary>
    [HttpPatch("antennas/{port}/power")]
    public async Task<IActionResult> UpdateAntennaPower(int port, [FromBody] double power)
    {
        _logger.LogInformation($"API: Aktualizacja mocy anteny {port} do {power}dBm");

        var config = _readerService.GetConfiguration();
        var antenna = config.Antennas.FirstOrDefault(a => a.Port == port);

        if (antenna == null)
        {
            return NotFound(new { message = $"Nie znaleziono anteny o porcie {port}" });
        }

        antenna.TransmitPower = power;
        var success = await _readerService.UpdateAntennaConfig(port, antenna);

        if (success)
        {
            return Ok(new { message = $"Moc anteny {port} zaktualizowana do {power}dBm" });
        }

        return StatusCode(500, new { message = "Nie udało się zaktualizować mocy anteny" });
    }

    /// <summary>
    /// Aktualizuje tylko próg RSSI anteny
    /// </summary>
    [HttpPatch("antennas/{port}/threshold")]
    public async Task<IActionResult> UpdateAntennaThreshold(int port, [FromBody] double threshold)
    {
        _logger.LogInformation($"API: Aktualizacja progu RSSI anteny {port} do {threshold}dBm");

        var config = _readerService.GetConfiguration();
        var antenna = config.Antennas.FirstOrDefault(a => a.Port == port);

        if (antenna == null)
        {
            return NotFound(new { message = $"Nie znaleziono anteny o porcie {port}" });
        }

        antenna.RssiThreshold = threshold;
        var success = await _readerService.UpdateAntennaConfig(port, antenna);

        if (success)
        {
            return Ok(new { message = $"Próg RSSI anteny {port} zaktualizowany do {threshold}dBm" });
        }

        return StatusCode(500, new { message = "Nie udało się zaktualizować progu RSSI" });
    }
}
