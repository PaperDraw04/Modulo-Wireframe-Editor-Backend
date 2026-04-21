using wireframe_api.DTOs.Requests;
using wireframe_api.DTOs.Responses;
using wireframe_api.Exceptions;
using wireframe_api.Models;
using wireframe_api.Repositories;

namespace wireframe_api.Services;

public class ComponenteService(IComponenteRepository componenteRepository, IProyectoRepository proyectoRepository, IEventoService eventoService) : IComponenteService
{
    private readonly IComponenteRepository _componenteRepository = componenteRepository;
    private readonly IProyectoRepository _proyectoRepository = proyectoRepository;
    private readonly IEventoService _eventoService = eventoService;

    public async Task<ComponenteResponse?> CreateAsync(string proyectoId, CrearComponenteRequest request, string userId)
    {
        ValidateCrearComponenteRequest(request);

        var componente = new Componente
        {
            Id = Guid.NewGuid().ToString(),
            Tipo = request.Tipo,
            Posicion = request.Posicion ?? new Posicion(),
            Dimension = request.Dimension ?? new Dimension(),
            Etiqueta = request.Etiqueta ?? string.Empty,
            RequisitoVinculado = request.RequisitoVinculado,
            ContenedorId = request.ContenedorId,
            Layout = request.Layout,
            Gap = request.Gap,
            Padding = request.Padding,
            Historial = new List<RegistroCambio>
            {
                new RegistroCambio
                {
                    Autor = userId,
                    Timestamp = DateTime.UtcNow,
                    TipoCambio = "CREACION"
                }
            }
        };

        var created = await _componenteRepository.AddAsync(proyectoId, componente);

        // Update project's ModificadoEn
        await UpdateProyectoModificadoEn(proyectoId);

        return ComponenteResponse.FromComponente(created);
    }

    public async Task<ComponenteResponse?> UpdateAsync(string proyectoId, string componenteId, ActualizarComponenteRequest request, string userId)
    {
        var componente = await _componenteRepository.GetByIdAsync(proyectoId, componenteId);
        if (componente is null)
        {
            throw new ComponenteNotFoundException(componenteId);
        }

        if (request.Tipo.HasValue)
        {
            ValidateTipoComponente(request.Tipo.Value);
            componente.Tipo = request.Tipo.Value;
        }

        if (request.Posicion is not null)
        {
            ValidatePosicion(request.Posicion);
            componente.Posicion = request.Posicion;
        }

        if (request.Dimension is not null)
        {
            ValidateDimension(request.Dimension);
            componente.Dimension = request.Dimension;
        }

        if (request.Etiqueta is not null)
        {
            ValidateEtiqueta(request.Etiqueta);
            componente.Etiqueta = request.Etiqueta;
        }

        if (request.RequisitoVinculado is not null)
        {
            componente.RequisitoVinculado = request.RequisitoVinculado;
        }

        if (request.ContenedorId is not null)
        {
            componente.ContenedorId = request.ContenedorId;
        }

        if (request.Layout is not null)
        {
            ValidateLayout(request.Layout);
            componente.Layout = request.Layout;
        }

        if (request.Gap.HasValue)
        {
            ValidateGap(request.Gap.Value);
            componente.Gap = request.Gap.Value;
        }

        if (request.Padding.HasValue)
        {
            ValidatePadding(request.Padding.Value);
            componente.Padding = request.Padding.Value;
        }

        // Add historial entry for update
        componente.Historial.Add(new RegistroCambio
        {
            Autor = userId,
            Timestamp = DateTime.UtcNow,
            TipoCambio = "ACTUALIZACION"
        });

        var updated = await _componenteRepository.UpdateAsync(proyectoId, componente);

        // Update project's ModificadoEn
        await UpdateProyectoModificadoEn(proyectoId);

        return updated is not null ? ComponenteResponse.FromComponente(updated) : null;
    }

    public async Task<bool> DeleteAsync(string proyectoId, string componenteId)
    {
        var componente = await _componenteRepository.GetByIdAsync(proyectoId, componenteId);
        if (componente is null)
        {
            throw new ComponenteNotFoundException(componenteId);
        }

        // If this is a container, clear nested components' ContenedorId
        if (componente.Tipo == TipoComponenteEnum.contenedor)
        {
            await _componenteRepository.UpdateNestedContenedorAsync(proyectoId, componenteId);
        }

        var deleted = await _componenteRepository.DeleteAsync(proyectoId, componenteId);

        // Update project's ModificadoEn
        await UpdateProposalModificadoEn(proyectoId);

        return deleted;
    }

    public async Task<ComponenteResponse?> VinculaRequisitoAsync(string componenteId, string requisitoId)
    {
        // Find the proyecto by componente
        var proyecto = await _proyectoRepository.GetAllAsync()
            .ContinueWith(t => t.Result.FirstOrDefault(p => p.Componentes?.Any(c => c.Id == componenteId) == true));
        
        if (proyecto is null)
        {
            throw new ComponenteNotFoundException(componenteId);
        }

        var componente = proyecto.Componentes?.FirstOrDefault(c => c.Id == componenteId);
        if (componente is null)
        {
            throw new ComponenteNotFoundException(componenteId);
        }

        // Update the requisito
        componente.RequisitoVinculado = requisitoId;
        
        // Add historial entry
        componente.Historial.Add(new RegistroCambio
        {
            Autor = "system",
            Timestamp = DateTime.UtcNow,
            TipoCambio = "VINCULACION_REQUISITO"
        });

        await _componenteRepository.UpdateAsync(proyecto.Id, componente);
        await UpdateProyectoModificadoEn(proyecto.Id);

        // Trigger COMPONENTE_VINCULADO event
        _ = _eventoService.PublicarComponenteVinculadoAsync(componenteId, requisitoId, proyecto.Id);

        return ComponenteResponse.FromComponente(componente);
    }

    private async Task UpdateProyectoModificadoEn(string proyectoId)
    {
        var proyecto = await _proyectoRepository.GetByIdAsync(proyectoId);
        if (proyecto is not null)
        {
            proyecto.ModificadoEn = DateTime.UtcNow;
            await _proyectoRepository.UpdateAsync(proyecto);
        }
    }

    private async Task UpdateProposalModificadoEn(string proyectoId)
    {
        await UpdateProyectoModificadoEn(proyectoId);
    }

    private static void ValidateCrearComponenteRequest(CrearComponenteRequest request)
    {
        ValidateTipoComponente(request.Tipo);
        ValidatePosicion(request.Posicion ?? new Posicion());
        ValidateDimension(request.Dimension ?? new Dimension());
        if (!string.IsNullOrEmpty(request.Etiqueta))
        {
            ValidateEtiqueta(request.Etiqueta);
        }
        if (!string.IsNullOrEmpty(request.Layout))
        {
            ValidateLayout(request.Layout);
        }
    }

    private static void ValidateTipoComponente(TipoComponenteEnum tipo)
    {
        if (!Enum.IsDefined(typeof(TipoComponenteEnum), tipo))
        {
            throw new ValidationException("Tipo", "Tipo must be botón, campoTexto, contenedor, tarjeta, icono, or texto");
        }
    }

    private static void ValidatePosicion(Posicion posicion)
    {
        if (posicion.X < 0)
        {
            throw new ValidationException("Posicion.X", "Posicion.X must be >= 0");
        }
        if (posicion.Y < 0)
        {
            throw new ValidationException("Posicion.Y", "Posicion.Y must be >= 0");
        }
    }

    private static void ValidateDimension(Dimension dimension)
    {
        if (dimension.Width <= 0)
        {
            throw new ValidationException("Dimension.Width", "Dimension.Width must be > 0");
        }
        if (dimension.Height <= 0)
        {
            throw new ValidationException("Dimension.Height", "Dimension.Height must be > 0");
        }
    }

    private static void ValidateEtiqueta(string etiqueta)
    {
        if (etiqueta.Length > 500)
        {
            throw new ValidationException("Etiqueta", "Etiqueta must not exceed 500 characters");
        }
    }

    private static void ValidateLayout(string layout)
    {
        if (layout != "vertical" && layout != "horizontal" && !string.IsNullOrEmpty(layout))
        {
            throw new ValidationException("Layout", "Layout must be vertical or horizontal");
        }
    }

    private static void ValidateGap(int gap)
    {
        if (gap < 0)
        {
            throw new ValidationException("Gap", "Gap must be >= 0");
        }
    }

    private static void ValidatePadding(int padding)
    {
        if (padding < 0)
        {
            throw new ValidationException("Padding", "Padding must be >= 0");
        }
    }
}