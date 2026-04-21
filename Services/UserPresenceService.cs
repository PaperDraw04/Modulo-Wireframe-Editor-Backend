using wireframe_api.Models;

namespace wireframe_api.Services;

public interface IUserPresenceService
{
    Task AddUserAsync(string connectionId, string userId, string nombre, string proyectoId);
    Task RemoveUserAsync(string connectionId, string proyectoId);
    Task<IReadOnlyList<ConnectedUser>> GetConnectedUsersAsync(string proyectoId);
    Task<bool> IsUserEditingAsync(string proyectoId, string componenteId, string excludeConnectionId);
    Task SetEditingAsync(string connectionId, string proyectoId, string componenteId);
    Task ClearEditingAsync(string connectionId, string proyectoId);
}

public class UserPresenceService : IUserPresenceService
{
    private readonly Dictionary<string, ConnectedUser> _connectedUsers = new();
    private readonly Dictionary<string, string> _connectionToProject = new();
    private readonly Dictionary<(string proyectoId, string componenteId), string> _editing = new();

    public Task AddUserAsync(string connectionId, string userId, string nombre, string proyectoId)
    {
        var user = new ConnectedUser
        {
            ConnectionId = connectionId,
            UserId = userId,
            Nombre = nombre,
            ProyectoId = proyectoId,
            ConectadoEn = DateTime.UtcNow
        };

        _connectedUsers[connectionId] = user;
        _connectionToProject[connectionId] = proyectoId;

        return Task.CompletedTask;
    }

    public Task RemoveUserAsync(string connectionId, string proyectoId)
    {
        _connectedUsers.Remove(connectionId);
        _connectionToProject.Remove(connectionId);

        var editingKeysToRemove = _editing
            .Where(kvp => kvp.Value == connectionId)
            .Select(kvp => kvp.Key)
            .ToList();

        foreach (var key in editingKeysToRemove)
        {
            _editing.Remove(key);
        }

        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<ConnectedUser>> GetConnectedUsersAsync(string proyectoId)
    {
        var users = _connectedUsers.Values
            .Where(u => u.ProyectoId == proyectoId)
            .ToList();

        return Task.FromResult<IReadOnlyList<ConnectedUser>>(users);
    }

    public Task<bool> IsUserEditingAsync(string proyectoId, string componenteId, string excludeConnectionId)
    {
        var key = (proyectoId, componenteId);
        if (_editing.TryGetValue(key, out var editingConnectionId))
        {
            return Task.FromResult(editingConnectionId != excludeConnectionId);
        }

        return Task.FromResult(false);
    }

    public Task SetEditingAsync(string connectionId, string proyectoId, string componenteId)
    {
        var key = (proyectoId, componenteId);
        _editing[key] = connectionId;
        return Task.CompletedTask;
    }

    public Task ClearEditingAsync(string connectionId, string proyectoId)
    {
        var keysToRemove = _editing
            .Where(kvp => kvp.Value == connectionId && kvp.Key.proyectoId == proyectoId)
            .Select(kvp => kvp.Key)
            .ToList();

        foreach (var key in keysToRemove)
        {
            _editing.Remove(key);
        }

        return Task.CompletedTask;
    }
}