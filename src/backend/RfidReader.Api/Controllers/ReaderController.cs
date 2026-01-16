using Microsoft.AspNetCore.Mvc;
using RfidReader.Api.Models;
using RfidReader.Api.Services;

namespace RfidReader.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReaderController : ControllerBase
{
    private readonly IRfidReaderService _readerService;
    private readonly ILogger<ReaderController> _logger;

    public ReaderController(
        IRfidReaderService readerService,
        ILogger<ReaderController> logger)
    {
        _readerService = readerService;
        _logger = logger;
    }

    /// <summary>
    /// Pobiera status czytnika RFID
    /// </summary>
    [HttpGet("status")]
    public ActionResult<ReaderStatus> GetStatus()
    {
        var status = _readerService.GetStatus();
        return Ok(status);
    }

    /// <summary>
    /// Połącz się z czytnikiem RFID
    /// </summary>
    [HttpPost("connect")]
    public async Task<IActionResult> Connect()
    {
        _logger.LogInformation("API: Łączenie z czytnikiem");

        var success = await _readerService.Connect();
        if (success)
        {
            return Ok(new { message = "Połączono z czytnikiem" });
        }

        return StatusCode(500, new { message = "Nie udało się połączyć z czytnikiem" });
    }

    /// <summary>
    /// Rozłącz się z czytnikiem RFID
    /// </summary>
    [HttpPost("disconnect")]
    public async Task<IActionResult> Disconnect()
    {
        _logger.LogInformation("API: Rozłączanie z czytnikiem");

        await _readerService.Disconnect();
        return Ok(new { message = "Rozłączono z czytnikiem" });
    }

    /// <summary>
    /// Rozpocznij odczyty tagów RFID
    /// </summary>
    [HttpPost("start")]
    public async Task<IActionResult> StartReading()
    {
        _logger.LogInformation("API: Rozpoczynanie odczytów");

        try
        {
            await _readerService.StartReading();
            return Ok(new { message = "Rozpoczęto odczyty RFID" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Błąd rozpoczynania odczytów");
            return StatusCode(500, new { message = ex.Message });
        }
    }

    /// <summary>
    /// Zatrzymaj odczyty tagów RFID
    /// </summary>
    [HttpPost("stop")]
    public async Task<IActionResult> StopReading()
    {
        _logger.LogInformation("API: Zatrzymywanie odczytów");

        await _readerService.StopReading();
        return Ok(new { message = "Zatrzymano odczyty RFID" });
    }
}
