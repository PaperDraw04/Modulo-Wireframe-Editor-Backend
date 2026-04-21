using wireframe_api.Models;
using wireframe_api.Services;
using Xunit;

namespace wireframe_api.Tests;

public class UserPresenceServiceTests
{
    private readonly UserPresenceService _service;

    public UserPresenceServiceTests()
    {
        _service = new UserPresenceService();
    }

    [Fact]
    public async Task AddUserAsync_AddsUserToConnectedUsers()
    {
        // Arrange
        var connectionId = "conn-1";
        var userId = "user-1";
        var nombre = "Test User";
        var proyectoId = "proyecto-1";

        // Act
        await _service.AddUserAsync(connectionId, userId, nombre, proyectoId);

        // Assert
        var users = await _service.GetConnectedUsersAsync(proyectoId);
        Assert.Single(users);
        Assert.Equal(userId, users[0].UserId);
        Assert.Equal(nombre, users[0].Nombre);
    }

    [Fact]
    public async Task RemoveUserAsync_RemovesUserFromConnectedUsers()
    {
        // Arrange
        var connectionId = "conn-1";
        var userId = "user-1";
        var nombre = "Test User";
        var proyectoId = "proyecto-1";

        await _service.AddUserAsync(connectionId, userId, nombre, proyectoId);

        // Act
        await _service.RemoveUserAsync(connectionId, proyectoId);

        // Assert
        var users = await _service.GetConnectedUsersAsync(proyectoId);
        Assert.Empty(users);
    }

    [Fact]
    public async Task GetConnectedUsersAsync_ReturnsOnlyUsersInProject()
    {
        // Arrange
        await _service.AddUserAsync("conn-1", "user-1", "User One", "proyecto-1");
        await _service.AddUserAsync("conn-2", "user-2", "User Two", "proyecto-1");
        await _service.AddUserAsync("conn-3", "user-3", "User Three", "proyecto-2");

        // Act
        var users = await _service.GetConnectedUsersAsync("proyecto-1");

        // Assert
        Assert.Equal(2, users.Count);
    }

    [Fact]
    public async Task SetEditingAsync_SetsEditingLock()
    {
        // Arrange
        var connectionId = "conn-1";
        var proyectoId = "proyecto-1";
        var componenteId = "comp-1";

        // Act
        await _service.SetEditingAsync(connectionId, proyectoId, componenteId);

        // Assert
        var isEditing = await _service.IsUserEditingAsync(proyectoId, componenteId, "other-connection");
        Assert.True(isEditing);
    }

    [Fact]
    public async Task IsUserEditingAsync_ExcludesSameConnection()
    {
        // Arrange
        var connectionId = "conn-1";
        var proyectoId = "proyecto-1";
        var componenteId = "comp-1";

        await _service.SetEditingAsync(connectionId, proyectoId, componenteId);

        // Act - same connection should not be considered a conflict
        var isEditing = await _service.IsUserEditingAsync(proyectoId, componenteId, connectionId);

        // Assert
        Assert.False(isEditing);
    }

    [Fact]
    public async Task ClearEditingAsync_ClearsEditingLock()
    {
        // Arrange
        var connectionId = "conn-1";
        var proyectoId = "proyecto-1";
        var componenteId = "comp-1";

        await _service.SetEditingAsync(connectionId, proyectoId, componenteId);

        // Act
        await _service.ClearEditingAsync(connectionId, proyectoId);

        // Assert
        var isEditing = await _service.IsUserEditingAsync(proyectoId, componenteId, "other-connection");
        Assert.False(isEditing);
    }

    [Fact]
    public async Task RemoveUserAsync_ClearsEditingLock()
    {
        // Arrange
        var connectionId = "conn-1";
        var proyectoId = "proyecto-1";
        var componenteId = "comp-1";

        await _service.SetEditingAsync(connectionId, proyectoId, componenteId);
        await _service.AddUserAsync(connectionId, "user-1", "Test", proyectoId);

        // Act
        await _service.RemoveUserAsync(connectionId, proyectoId);

        // Assert
        var isEditing = await _service.IsUserEditingAsync(proyectoId, componenteId, "other-connection");
        Assert.False(isEditing);
    }
}