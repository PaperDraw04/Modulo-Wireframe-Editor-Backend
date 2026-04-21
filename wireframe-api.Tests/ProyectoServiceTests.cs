using Moq;
using wireframe_api.DTOs.Requests;
using wireframe_api.DTOs.Responses;
using wireframe_api.Exceptions;
using wireframe_api.Models;
using wireframe_api.Repositories;
using wireframe_api.Services;
using Xunit;

namespace wireframe_api.Tests;

public class ProyectoServiceTests
{
    private readonly Mock<IProyectoRepository> _mockRepository;
    private readonly Mock<IEventoService> _mockEventoService;
    private readonly ProyectoService _service;

    public ProyectoServiceTests()
    {
        _mockRepository = new Mock<IProyectoRepository>();
        _mockEventoService = new Mock<IEventoService>();
        _service = new ProyectoService(_mockRepository.Object, _mockEventoService.Object);
    }

    [Fact]
    public async Task CreateAsync_WithValidRequest_ReturnsCreatedProyecto()
    {
        // Arrange
        var request = new CrearProyectoRequest
        {
            Nombre = "Test Project",
            TipoDispositivo = TipoDispositivoEnum.escritorio
        };

        Proyecto? capturedProyecto = null;
        _mockRepository.Setup(r => r.CreateAsync(It.IsAny<Proyecto>()))
            .Callback<Proyecto>(p => capturedProyecto = p)
            .ReturnsAsync((Proyecto p) => p);

        // Act
        var result = await _service.CreateAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test Project", result.Nombre);
        Assert.Equal("escritorio", result.TipoDispositivo);
        Assert.NotEqual(Guid.Empty.ToString(), result.Id);
        _mockRepository.Verify(r => r.CreateAsync(It.IsAny<Proyecto>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WithEmptyNombre_ThrowsValidationException()
    {
        // Arrange
        var request = new CrearProyectoRequest
        {
            Nombre = "",
            TipoDispositivo = TipoDispositivoEnum.escritorio
        };

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(() => _service.CreateAsync(request));
    }

    [Fact]
    public async Task CreateAsync_WithInvalidTipoDispositivo_ThrowsValidationException()
    {
        // Arrange
        var request = new CrearProyectoRequest
        {
            Nombre = "Test Project",
            TipoDispositivo = (TipoDispositivoEnum)999 // Invalid
        };

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(() => _service.CreateAsync(request));
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllProjects()
    {
        // Arrange
        var proyectos = new List<Proyecto>
        {
            new Proyecto { Id = "1", Nombre = "Project 1", TipoDispositivo = TipoDispositivoEnum.escritorio },
            new Proyecto { Id = "2", Nombre = "Project 2", TipoDispositivo = TipoDispositivoEnum.tablet }
        };

        _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(proyectos);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetByIdAsync_WithExistingId_ReturnsProyecto()
    {
        // Arrange
        var proyecto = new Proyecto
        {
            Id = "test-id",
            Nombre = "Test Project",
            TipoDispositivo = TipoDispositivoEnum.escritorio
        };

        _mockRepository.Setup(r => r.GetByIdAsync("test-id")).ReturnsAsync(proyecto);

        // Act
        var result = await _service.GetByIdAsync("test-id");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("test-id", result.Id);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistingId_ThrowsProyectoNotFoundException()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetByIdAsync("non-existing")).ReturnsAsync((Proyecto?)null);

        // Act & Assert
        await Assert.ThrowsAsync<ProyectoNotFoundException>(() => _service.GetByIdAsync("non-existing"));
    }

    [Fact]
    public async Task UpdateAsync_WithValidRequest_ReturnsUpdatedProyecto()
    {
        // Arrange
        var existingProyecto = new Proyecto
        {
            Id = "test-id",
            Nombre = "Original Name",
            TipoDispositivo = TipoDispositivoEnum.escritorio
        };

        _mockRepository.Setup(r => r.GetByIdAsync("test-id")).ReturnsAsync(existingProyecto);
        _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<Proyecto>()))
            .ReturnsAsync((Proyecto p) => p);

        var request = new ActualizarProyectoRequest
        {
            Nombre = "Updated Name"
        };

        // Act
        var result = await _service.UpdateAsync("test-id", request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Updated Name", result.Nombre);
    }

    [Fact]
    public async Task UpdateAsync_WithPartialUpdate_OnlyUpdatesProvidedFields()
    {
        // Arrange
        var existingProyecto = new Proyecto
        {
            Id = "test-id",
            Nombre = "Original Name",
            TipoDispositivo = TipoDispositivoEnum.escritorio
        };

        _mockRepository.Setup(r => r.GetByIdAsync("test-id")).ReturnsAsync(existingProyecto);
        _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<Proyecto>()))
            .ReturnsAsync((Proyecto p) => p);

        var request = new ActualizarProyectoRequest
        {
            TipoDispositivo = TipoDispositivoEnum.móvil
        };

        // Act
        var result = await _service.UpdateAsync("test-id", request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Original Name", result.Nombre); // Unchanged
        Assert.Equal("móvil", result.TipoDispositivo); // Updated
    }

    [Fact]
    public async Task DeleteAsync_WithExistingId_ReturnsTrue()
    {
        // Arrange
        var proyecto = new Proyecto
        {
            Id = "test-id",
            Nombre = "Test Project",
            TipoDispositivo = TipoDispositivoEnum.escritorio
        };

        _mockRepository.Setup(r => r.GetByIdAsync("test-id")).ReturnsAsync(proyecto);
        _mockRepository.Setup(r => r.DeleteAsync("test-id")).ReturnsAsync(true);

        // Act
        var result = await _service.DeleteAsync("test-id");

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task DeleteAsync_WithNonExistingId_ThrowsProyectoNotFoundException()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetByIdAsync("non-existing")).ReturnsAsync((Proyecto?)null);

        // Act & Assert
        await Assert.ThrowsAsync<ProyectoNotFoundException>(() => _service.DeleteAsync("non-existing"));
    }
}