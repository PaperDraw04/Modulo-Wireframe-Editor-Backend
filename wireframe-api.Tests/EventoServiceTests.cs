using wireframe_api.Config;
using wireframe_api.DTOs;
using wireframe_api.Services;
using Xunit;

namespace wireframe_api.Tests;

public class EventoServiceTests
{
    private readonly AgileCoreConfig _config;

    public EventoServiceTests()
    {
        _config = new AgileCoreConfig
        {
            EventsEndpoint = "http://localhost:5000/api/events",
            TimeoutMs = 5000
        };
    }

    [Fact]
    public async Task PublicarAsync_WithValidEvento_DoesNotThrow()
    {
        // Arrange - use a real HttpClient (will fail to connect but that's expected for fire-and-forget)
        using var httpClient = new HttpClient();
        var service = new EventoService(httpClient, _config);

        var evento = new EventoDto
        {
            Tipo = "PROYECTO_CREADO",
            IdProyecto = "test-proyecto-123",
            Nombre = "Test Project",
            IdUsuario = "user-123",
            Timestamp = DateTime.UtcNow
        };

        // Act & Assert - should not throw even if HTTP fails (fire-and-forget)
        var exception = await Record.ExceptionAsync(async () =>
        {
            await service.PublicarAsync(evento);
        });

        Assert.Null(exception);
    }

    [Fact]
    public async Task PublicarProyectoCreadoAsync_WithValidParams_ReturnsCompletedTask()
    {
        // Arrange
        using var httpClient = new HttpClient();
        var service = new EventoService(httpClient, _config);

        // Act
        var task = service.PublicarProyectoCreadoAsync("proyecto-123", "Test Project", "user-123");

        // Assert - should return completed task (fire-and-forget)
        Assert.NotNull(task);
        Assert.True(task.IsCompleted);
    }

    [Fact]
    public async Task PublicarComponenteVinculadoAsync_WithValidParams_ReturnsCompletedTask()
    {
        // Arrange
        using var httpClient = new HttpClient();
        var service = new EventoService(httpClient, _config);

        // Act
        var task = service.PublicarComponenteVinculadoAsync("componente-123", "requisito-456", "proyecto-789");

        // Assert - should return completed task (fire-and-forget)
        Assert.NotNull(task);
        Assert.True(task.IsCompleted);
    }

    [Theory]
    [InlineData("PROYECTO_CREADO")]
    [InlineData("COMPONENTE_VINCULADO")]
    public async Task PublicarAsync_WithDifferentEventTypes_DoesNotThrow(string eventType)
    {
        // Arrange
        using var httpClient = new HttpClient();
        var service = new EventoService(httpClient, _config);

        var evento = new EventoDto
        {
            Tipo = eventType,
            IdProyecto = "test-id",
            Timestamp = DateTime.UtcNow
        };

        // Act & Assert
        var exception = await Record.ExceptionAsync(async () =>
        {
            await service.PublicarAsync(evento);
        });

        Assert.Null(exception);
    }
}