using wireframe_api.Models;
using wireframe_api.Services;
using Xunit;

namespace wireframe_api.Tests;

public class SerializacionServiceTests
{
    private readonly SerializacionService _service;

    public SerializacionServiceTests()
    {
        _service = new SerializacionService();
    }

    [Fact]
    public void ToXml_WithProyecto_GeneratesValidXml()
    {
        // Arrange
        var proyecto = new Proyecto
        {
            Id = "test-id",
            Nombre = "Test Project",
            TipoDispositivo = TipoDispositivoEnum.escritorio,
            Componentes = new List<Componente>
            {
                new Componente
                {
                    Id = "comp-1",
                    Tipo = TipoComponenteEnum.botón,
                    Posicion = new Posicion { X = 10, Y = 20 },
                    Dimension = new Dimension { Width = 100, Height = 50 },
                    Etiqueta = "Click Me"
                }
            },
            CreadoEn = DateTime.UtcNow,
            ModificadoEn = DateTime.UtcNow
        };

        // Act
        var xml = _service.ToXml(proyecto);

        // Assert
        Assert.NotNull(xml);
        Assert.Contains("<?xml version=\"1.0\" encoding=\"UTF-8\"?>", xml);
        Assert.Contains("<wireframe xmlns=\"http://agile.uci.cu/wireframe\">", xml);
        Assert.Contains("<id>test-id</id>", xml);
        Assert.Contains("<nombre>Test Project</nombre>", xml);
        Assert.Contains("<tipoDispositivo>escritorio</tipoDispositivo>", xml);
    }

    [Fact]
    public void ToXml_WithComponents_IncludesAllComponents()
    {
        // Arrange
        var proyecto = new Proyecto
        {
            Id = "test-id",
            Nombre = "Test Project",
            TipoDispositivo = TipoDispositivoEnum.tablet,
            Componentes = new List<Componente>
            {
                new Componente
                {
                    Id = "comp-1",
                    Tipo = TipoComponenteEnum.botón,
                    Posicion = new Posicion { X = 0, Y = 0 },
                    Dimension = new Dimension { Width = 100, Height = 50 },
                    Etiqueta = "Button"
                },
                new Componente
                {
                    Id = "comp-2",
                    Tipo = TipoComponenteEnum.campoTexto,
                    Posicion = new Posicion { X = 50, Y = 0 },
                    Dimension = new Dimension { Width = 200, Height = 40 }
                }
            },
            CreadoEn = DateTime.UtcNow,
            ModificadoEn = DateTime.UtcNow
        };

        // Act
        var xml = _service.ToXml(proyecto);

        // Assert
        Assert.Contains("<componente id=\"comp-1\"", xml);
        Assert.Contains("<componente id=\"comp-2\"", xml);
    }

    [Fact]
    public void ToXml_WithEmptyComponents_GeneratesValidXml()
    {
        // Arrange
        var proyecto = new Proyecto
        {
            Id = "test-id",
            Nombre = "Empty Project",
            TipoDispositivo = TipoDispositivoEnum.móvil,
            Componentes = new List<Componente>(),
            CreadoEn = DateTime.UtcNow,
            ModificadoEn = DateTime.UtcNow
        };

        // Act
        var xml = _service.ToXml(proyecto);

        // Assert
        Assert.NotNull(xml);
        Assert.Contains("<componentes>", xml);
    }

    [Fact]
    public void ToXml_WithRequisitoVinculado_IncludesRequisito()
    {
        // Arrange
        var proyecto = new Proyecto
        {
            Id = "test-id",
            Nombre = "Test Project",
            TipoDispositivo = TipoDispositivoEnum.escritorio,
            Componentes = new List<Componente>
            {
                new Componente
                {
                    Id = "comp-1",
                    Tipo = TipoComponenteEnum.tarjeta,
                    Posicion = new Posicion { X = 0, Y = 0 },
                    Dimension = new Dimension { Width = 300, Height = 200 },
                    RequisitoVinculado = "REQ-001"
                }
            },
            CreadoEn = DateTime.UtcNow,
            ModificadoEn = DateTime.UtcNow
        };

        // Act
        var xml = _service.ToXml(proyecto);

        // Assert
        Assert.Contains("<requisitoVinculado>REQ-001</requisitoVinculado>", xml);
    }

    [Fact]
    public void ToXml_WithNullRequisito_GeneratesValidXml()
    {
        // Arrange
        var proyecto = new Proyecto
        {
            Id = "test-id",
            Nombre = "Test Project",
            TipoDispositivo = TipoDispositivoEnum.escritorio,
            Componentes = new List<Componente>
            {
                new Componente
                {
                    Id = "comp-1",
                    Tipo = TipoComponenteEnum.texto,
                    Posicion = new Posicion { X = 0, Y = 0 },
                    Dimension = new Dimension { Width = 100, Height = 50 },
                    RequisitoVinculado = null
                }
            },
            CreadoEn = DateTime.UtcNow,
            ModificadoEn = DateTime.UtcNow
        };

        // Act
        var xml = _service.ToXml(proyecto);

        // Assert
        Assert.NotNull(xml);
        // Should not have requisitoVinculado element or have empty one
        Assert.DoesNotContain("<requisitoVinculado>REQ", xml);
    }

    [Fact]
    public void ToXml_MatchesXsdSchema()
    {
        // Arrange
        var proyecto = new Proyecto
        {
            Id = "schema-test",
            Nombre = "Schema Test",
            TipoDispositivo = TipoDispositivoEnum.escritorio,
            Componentes = new List<Componente>
            {
                new Componente
                {
                    Id = "c1",
                    Tipo = TipoComponenteEnum.contenedor,
                    Posicion = new Posicion { X = 10, Y = 20 },
                    Dimension = new Dimension { Width = 300, Height = 400 },
                    Etiqueta = "Container"
                }
            },
            CreadoEn = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            ModificadoEn = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc)
        };

        // Act
        var xml = _service.ToXml(proyecto);

        // Assert - Verify structure matches XSD requirements
        Assert.Contains("xmlns=\"http://agile.uci.cu/wireframe\"", xml);
        Assert.Contains("<metadata>", xml);
        Assert.Contains("<componentes>", xml);
        Assert.Contains("id=\"c1\"", xml);
        Assert.Contains("tipo=\"contenedor\"", xml);
        Assert.Contains("x=\"10\"", xml);
        Assert.Contains("y=\"20\"", xml);
        Assert.Contains("width=\"300\"", xml);
        Assert.Contains("height=\"400\"", xml);
    }
}