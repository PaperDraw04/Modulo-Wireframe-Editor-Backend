using Microsoft.AspNetCore.SignalR;
using wireframe_api.DTOs.Responses;
using wireframe_api.Models;
using wireframe_api.Services;

namespace wireframe_api.Hubs;

public class WireframeHub : Hub
{
    private readonly IUserPresenceService _userPresenceService;
    private readonly ILogger<WireframeHub> _logger;

    public WireframeHub(IUserPresenceService userPresenceService, ILogger<WireframeHub> logger)
    {
        _userPresenceService = userPresenceService;
        _logger = logger;
    }

    public async Task JoinProject(string proyectoId, string userId, string nombre)
    {
        var connectionId = Context.ConnectionId;

        // Add user to presence tracking
        await _userPresenceService.AddUserAsync(connectionId, userId, nombre, proyectoId);

        // Add to SignalR group for this project
        await Groups.AddToGroupAsync(connectionId, $"proyecto-{proyectoId}");

        _logger.LogInformation("User {UserId} ({Nombre}) joined project {ProyectoId}", userId, nombre, proyectoId);

        // Broadcast to all users in the project that someone connected
        await Clients.OthersInGroup($"proyecto-{proyectoId}").SendAsync("UsuarioConectado", userId, nombre);
    }

    public async Task LeaveProject(string proyectoId, string userId, string nombre)
    {
        var connectionId = Context.ConnectionId;

        // Remove from presence tracking
        await _userPresenceService.RemoveUserAsync(connectionId, proyectoId);

        // Remove from SignalR group
        await Groups.RemoveFromGroupAsync(connectionId, $"proyecto-{proyectoId}");

        _logger.LogInformation("User {UserId} ({Nombre}) left project {ProyectoId}", userId, nombre, proyectoId);

        // Broadcast to remaining users that someone disconnected
        await Clients.OthersInGroup($"proyecto-{proyectoId}").SendAsync("UsuarioDesconectado", userId);
    }

    public async Task UpdateComponente(string proyectoId, ComponenteResponse componente, string userId, string userName)
    {
        var connectionId = Context.ConnectionId;

        // Check for conflict - is someone else editing this componente?
        var hasConflict = await _userPresenceService.IsUserEditingAsync(proyectoId, componente.Id, connectionId);

        if (hasConflict)
        {
            _logger.LogWarning("Conflict detected for componente {ComponenteId} in project {ProyectoId} by user {UserId}",
                componente.Id, proyectoId, userId);

            // Notify the other user they won the conflict
            await Clients.OthersInGroup($"proyecto-{proyectoId}").SendAsync("ConflictoDetectado", componente.Id, userName);

            // Send conflict info to current user
            await Clients.Caller.SendAsync("ConflictoDetectado", componente.Id, userName);

            return;
        }

        // Set this user as editing this componente
        await _userPresenceService.SetEditingAsync(connectionId, proyectoId, componente.Id);

        _logger.LogDebug("User {UserId} updating componente {ComponenteId} in project {ProyectoId}",
            userId, componente.Id, proyectoId);

        // Broadcast the update to all other users in the project
        await Clients.OthersInGroup($"proyecto-{proyectoId}").SendAsync("ComponenteActualizado", componente);

        // Clear the editing lock after sending
        await _userPresenceService.ClearEditingAsync(connectionId, proyectoId);
    }

    public async Task StartEditing(string proyectoId, string componenteId, string userId)
    {
        var connectionId = Context.ConnectionId;

        // Check for conflict
        var hasConflict = await _userPresenceService.IsUserEditingAsync(proyectoId, componenteId, connectionId);

        if (hasConflict)
        {
            _logger.LogWarning("Conflict: User {UserId} tried to edit {ComponenteId} but someone else is editing", 
                userId, componenteId);

            await Clients.Caller.SendAsync("ConflictoDetectado", componenteId, userId);
            return;
        }

        await _userPresenceService.SetEditingAsync(connectionId, proyectoId, componenteId);
    }

    public async Task StopEditing(string proyectoId, string componenteId)
    {
        var connectionId = Context.ConnectionId;
        await _userPresenceService.ClearEditingAsync(connectionId, proyectoId);
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var connectionId = Context.ConnectionId;

        // Find the user's project and remove them
        try
        {
            await _userPresenceService.RemoveUserAsync(connectionId, string.Empty);
        }
        catch
        {
            // Ignore errors during cleanup
        }

        await base.OnDisconnectedAsync(exception);
    }

    public async Task<List<ConnectedUserInfo>> ListConnectedUsers(string proyectoId)
    {
        var users = await _userPresenceService.GetConnectedUsersAsync(proyectoId);
        return users.Select(u => new ConnectedUserInfo
        {
            UserId = u.UserId,
            Nombre = u.Nombre,
            ConectadoEn = u.ConectadoEn
        }).ToList();
    }
}

public class ConnectedUserInfo
{
    public string UserId { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public DateTime ConectadoEn { get; set; }
}