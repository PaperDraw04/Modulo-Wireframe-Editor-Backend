using Moq;
using wireframe_api.DTOs.Requests;
using wireframe_api.DTOs.Responses;
using wireframe_api.Exceptions;
using wireframe_api.Models;
using wireframe_api.Repositories;
using wireframe_api.Services;
using Xunit;

namespace wireframe_api.Tests;

public class ComponenteServiceTests
{
    private readonly Mock<IComponenteRepository> _mockComponenteRepository;
    private readonly Mock<IProyectoRepository> _mockProyectoRepository;
    private readonly Mock<IEventoService> _mockEventoService;
    private readonly ComponenteService _service;

    public ComponenteServiceTests()
    {
        _mockComponenteRepository = new Mock<IComponenteRepository>();
        _mockProyectoRepository = new Mock<IProyectoRepository>();
        _mockEventoService = new Mock<IEventoService>();
        _service = new ComponenteService(_mockComponenteRepository.Object, _mockProyectoRepository.Object, _mockEventoService.Object);
    }

    [Fact]
    public async Task CreateAsync_WithValidRequest_ReturnsCreatedComponente()
    {
        // Arrange
        var request = new CrearComponenteRequest
        {
            Tipo = TipoComponenteEnum.botón,
            Posicion = new Posicion { X = 10, Y = 20 },
            Dimension = new Dimension { Width = 100, Height = 50 },
            Etiqueta = "Click Me"
        };

        _mockComponenteRepository.Setup(r => r.AddAsync(It.IsAny<string>(), It.IsAny<Componente>()))
            .ReturnsAsync((string pid, Componente c) => c);

        // Act
        var result = await _service.CreateAsync("proyecto-id", request, "user-1");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("botón", result.Tipo);
        Assert.Equal(10, result.Posicion.X);
        Assert.Equal(20, result.Posicion.Y);
        Assert.Equal(100, result.Dimension.Width);
        Assert.Equal(50, result.Dimension.Height);
        Assert.Equal("Click Me", result.Etiqueta);
    }

    [Fact]
    public async Task CreateAsync_AddsHistorialEntry()
    {
        // Arrange
        var request = new CrearComponenteRequest
        {
            Tipo = TipoComponenteEnum.botón,
            Posicion = new Posicion { X = 0, Y = 0 },
            Dimension = new Dimension { Width = 100, Height = 50 }
        };

        Componente? created = null;
        _mockComponenteRepository.Setup(r => r.AddAsync(It.IsAny<string>(), It.IsAny<Componente>()))
            .Callback<string, Componente>((pid, c) => created = c)
            .ReturnsAsync((string pid, Componente c) => c);

        _mockProyectoRepository.Setup(r => r.UpdateAsync(It.IsAny<Proyecto>()))
            .ReturnsAsync((Proyecto p) => p);

        // Act
        var result = await _service.CreateAsync("proyecto-id", request, "user-1");

        // Assert
        Assert.NotNull(result);
        Assert.Single(result.Historial);
        Assert.Equal("CREACION", result.Historial[0].TipoCambio);
        Assert.Equal("user-1", result.Historial[0].Autor);
    }

    [Fact]
    public async Task CreateAsync_WithInvalidTipo_ThrowsValidationException()
    {
        // Arrange
        var request = new CrearComponenteRequest
        {
            Tipo = (TipoComponenteEnum)999, // Invalid
            Posicion = new Posicion { X = 0, Y = 0 },
            Dimension = new Dimension { Width = 100, Height = 50 }
        };

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(() => 
            _service.CreateAsync("proyecto-id", request, "user-1"));
    }

    [Fact]
    public async Task CreateAsync_WithNegativePosition_ThrowsValidationException()
    {
        // Arrange
        var request = new CrearComponenteRequest
        {
            Tipo = TipoComponenteEnum.botón,
            Posicion = new Posicion { X = -1, Y = 0 },
            Dimension = new Dimension { Width = 100, Height = 50 }
        };

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(() => 
            _service.CreateAsync("proyecto-id", request, "user-1"));
    }

    [Fact]
    public async Task CreateAsync_WithZeroDimension_ThrowsValidationException()
    {
        // Arrange
        var request = new CrearComponenteRequest
        {
            Tipo = TipoComponenteEnum.botón,
            Posicion = new Posicion { X = 0, Y = 0 },
            Dimension = new Dimension { Width = 0, Height = 50 }
        };

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(() => 
            _service.CreateAsync("proyecto-id", request, "user-1"));
    }

    [Fact]
    public async Task UpdateAsync_WithValidRequest_ReturnsUpdatedComponente()
    {
        // Arrange
        var existingComponente = new Componente
        {
            Id = "comp-id",
            Tipo = TipoComponenteEnum.botón,
            Posicion = new Posicion { X = 10, Y = 20 },
            Dimension = new Dimension { Width = 100, Height = 50 }
        };

        _mockComponenteRepository.Setup(r => r.GetByIdAsync("proyecto-id", "comp-id"))
            .ReturnsAsync(existingComponente);
        _mockComponenteRepository.Setup(r => r.UpdateAsync(It.IsAny<string>(), It.IsAny<Componente>()))
            .ReturnsAsync((string pid, Componente c) => c);

        _mockProyectoRepository.Setup(r => r.UpdateAsync(It.IsAny<Proyecto>()))
            .ReturnsAsync((Proyecto p) => p);

        var request = new ActualizarComponenteRequest
        {
            Etiqueta = "Updated Label"
        };

        // Act
        var result = await _service.UpdateAsync("proyecto-id", "comp-id", request, "user-1");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Updated Label", result.Etiqueta);
    }

    [Fact]
    public async Task UpdateAsync_AddsHistorialEntry()
    {
        // Arrange
        var existingComponente = new Componente
        {
            Id = "comp-id",
            Tipo = TipoComponenteEnum.botón,
            Posicion = new Posicion { X = 0, Y = 0 },
            Dimension = new Dimension { Width = 100, Height = 50 },
            Historial = new List<RegistroCambio>
            {
                new RegistroCambio { Autor = "user-1", Timestamp = DateTime.UtcNow, TipoCambio = "CREACION" }
            }
        };

        _mockComponenteRepository.Setup(r => r.GetByIdAsync("proyecto-id", "comp-id"))
            .ReturnsAsync(existingComponente);
        _mockComponenteRepository.Setup(r => r.UpdateAsync(It.IsAny<string>(), It.IsAny<Componente>()))
            .ReturnsAsync((string pid, Componente c) => c);

        _mockProyectoRepository.Setup(r => r.UpdateAsync(It.IsAny<Proyecto>()))
            .ReturnsAsync((Proyecto p) => p);

        var request = new ActualizarComponenteRequest
        {
            Etiqueta = "Changed"
        };

        // Act
        var result = await _service.UpdateAsync("proyecto-id", "comp-id", request, "user-2");

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Historial.Count);
        Assert.Equal("ACTUALIZACION", result.Historial[1].TipoCambio);
        Assert.Equal("user-2", result.Historial[1].Autor);
    }

    [Fact]
    public async Task UpdateAsync_WithNonExistingId_ThrowsComponenteNotFoundException()
    {
        // Arrange
        _mockComponenteRepository.Setup(r => r.GetByIdAsync("proyecto-id", "non-existing"))
            .ReturnsAsync((Componente?)null);

        // Act & Assert
        await Assert.ThrowsAsync<ComponenteNotFoundException>(() => 
            _service.UpdateAsync("proyecto-id", "non-existing", new ActualizarComponenteRequest(), "user-1"));
    }

    [Fact]
    public async Task DeleteAsync_WithExistingId_ReturnsTrue()
    {
        // Arrange
        var existingComponente = new Componente
        {
            Id = "comp-id",
            Tipo = TipoComponenteEnum.botón
        };

        _mockComponenteRepository.Setup(r => r.GetByIdAsync("proyecto-id", "comp-id"))
            .ReturnsAsync(existingComponente);
        _mockComponenteRepository.Setup(r => r.DeleteAsync("proyecto-id", "comp-id"))
            .ReturnsAsync(true);

        _mockProyectoRepository.Setup(r => r.GetByIdAsync("proyecto-id"))
            .ReturnsAsync(new Proyecto { Id = "proyecto-id" });
        _mockProyectoRepository.Setup(r => r.UpdateAsync(It.IsAny<Proyecto>()))
            .ReturnsAsync((Proyecto p) => p);

        // Act
        var result = await _service.DeleteAsync("proyecto-id", "comp-id");

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task DeleteAsync_WithNonExistingId_ThrowsComponenteNotFoundException()
    {
        // Arrange
        _mockComponenteRepository.Setup(r => r.GetByIdAsync("proyecto-id", "non-existing"))
            .ReturnsAsync((Componente?)null);

        // Act & Assert
        await Assert.ThrowsAsync<ComponenteNotFoundException>(() => 
            _service.DeleteAsync("proyecto-id", "non-existing"));
    }

    [Fact]
    public async Task DeleteAsync_WhenContenedor_ClearsNestedContenedor()
    {
        // Arrange
        var existingComponente = new Componente
        {
            Id = "contenedor-id",
            Tipo = TipoComponenteEnum.contenedor
        };

        _mockComponenteRepository.Setup(r => r.GetByIdAsync("proyecto-id", "contenedor-id"))
            .ReturnsAsync(existingComponente);
        _mockComponenteRepository.Setup(r => r.UpdateNestedContenedorAsync("proyecto-id", "contenedor-id"))
            .Returns(Task.CompletedTask);
        _mockComponenteRepository.Setup(r => r.DeleteAsync("proyecto-id", "contenedor-id"))
            .ReturnsAsync(true);

        _mockProyectoRepository.Setup(r => r.GetByIdAsync("proyecto-id"))
            .ReturnsAsync(new Proyecto { Id = "proyecto-id" });
        _mockProyectoRepository.Setup(r => r.UpdateAsync(It.IsAny<Proyecto>()))
            .ReturnsAsync((Proyecto p) => p);

        // Act
        var result = await _service.DeleteAsync("proyecto-id", "contenedor-id");

        // Assert
        Assert.True(result);
        _mockComponenteRepository.Verify(r => r.UpdateNestedContenedorAsync("proyecto-id", "contenedor-id"), Times.Once);
    }
}