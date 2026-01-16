using Microsoft.AspNetCore.SignalR;
using RfidReader.Api.Models;

namespace RfidReader.Api.Hubs;

/// <summary>
/// SignalR Hub do real-time komunikacji odczytów RFID
/// </summary>
public class RfidHub : Hub
{
    private readonly ILogger<RfidHub> _logger;

    public RfidHub(ILogger<RfidHub> logger)
    {
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        _logger.LogInformation($"Client connected: {Context.ConnectionId}");
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _logger.LogInformation($"Client disconnected: {Context.ConnectionId}");
        await base.OnDisconnectedAsync(exception);
    }

    /// <summary>
    /// Wysyła odczyt tagu do wszystkich podłączonych klientów
    /// </summary>
    public async Task BroadcastTagRead(TagReadEvent tagRead)
    {
        await Clients.All.SendAsync("TagRead", tagRead);
    }

    /// <summary>
    /// Wysyła aktualizację statusu czytnika
    /// </summary>
    public async Task BroadcastReaderStatus(ReaderStatus status)
    {
        await Clients.All.SendAsync("ReaderStatus", status);
    }
}
