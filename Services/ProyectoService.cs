using wireframe_api.DTOs.Requests;
using wireframe_api.DTOs.Responses;
using wireframe_api.Exceptions;
using wireframe_api.Models;
using wireframe_api.Repositories;

namespace wireframe_api.Services;

public class ProyectoService(IProyectoRepository repository, IEventoService eventoService) : IProyectoService
{
    private readonly IProyectoRepository _repository = repository;
    private readonly IEventoService _eventoService = eventoService;

    public async Task<ProyectoResponse> CreateAsync(CrearProyectoRequest request)
    {
        ValidateCrearProyectoRequest(request);

        var proyecto = new Proyecto
        {
            Id = Guid.NewGuid().ToString(),
            Nombre = request.Nombre,
            TipoDispositivo = request.TipoDispositivo,
            Componentes = new List<Componente>(),
            CreadoEn = DateTime.UtcNow,
            ModificadoEn = DateTime.UtcNow
        };

        var created = await _repository.CreateAsync(proyecto);

        // Trigger PROYECTO_CREADO event
        _ = _eventoService.PublicarProyectoCreadoAsync(created.Id, created.Nombre, "system");

        return ProyectoResponse.FromProyecto(created);
    }

    public async Task<List<ProyectoMetadataResponse>> GetAllAsync()
    {
        var proyectos = await _repository.GetAllAsync();
        return proyectos.Select(p => new ProyectoMetadataResponse
        {
            Id = p.Id,
            Nombre = p.Nombre,
            TipoDispositivo = p.TipoDispositivo.ToString(),
            CreadoEn = p.CreadoEn,
            ModificadoEn = p.ModificadoEn,
            CantidadComponentes = p.Componentes?.Count ?? 0
        }).ToList();
    }

    public async Task<ProyectoResponse?> GetByIdAsync(string id)
    {
        var proyecto = await _repository.GetByIdAsync(id);
        if (proyecto is null)
        {
            throw new ProyectoNotFoundException(id);
        }
        return ProyectoResponse.FromProyecto(proyecto);
    }

    public async Task<ProyectoResponse?> UpdateAsync(string id, ActualizarProyectoRequest request)
    {
        var proyecto = await _repository.GetByIdAsync(id);
        if (proyecto is null)
        {
            throw new ProyectoNotFoundException(id);
        }

        if (!string.IsNullOrWhiteSpace(request.Nombre))
        {
            ValidateNombre(request.Nombre);
            proyecto.Nombre = request.Nombre;
        }

        if (request.TipoDispositivo.HasValue)
        {
            ValidateTipoDispositivo(request.TipoDispositivo.Value);
            proyecto.TipoDispositivo = request.TipoDispositivo.Value;
        }

        proyecto.ModificadoEn = DateTime.UtcNow;

        var updated = await _repository.UpdateAsync(proyecto);
        return updated is not null ? ProyectoResponse.FromProyecto(updated) : null;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var exists = await _repository.GetByIdAsync(id);
        if (exists is null)
        {
            throw new ProyectoNotFoundException(id);
        }
        return await _repository.DeleteAsync(id);
    }

    public async Task<ProyectoResponse?> GetByComponenteIdAsync(string componenteId)
    {
        var proyectos = await _repository.GetAllAsync();
        var proyecto = proyectos.FirstOrDefault(p => p.Componentes?.Any(c => c.Id == componenteId) == true);
        return proyecto is not null ? ProyectoResponse.FromProyecto(proyecto) : null;
    }

    private static void ValidateCrearProyectoRequest(CrearProyectoRequest request)
    {
        ValidateNombre(request.Nombre);
        ValidateTipoDispositivo(request.TipoDispositivo);
    }

    private static void ValidateNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ValidationException("Nombre", "Nombre is required");
        }
        if (nombre.Length > 200)
        {
            throw new ValidationException("Nombre", "Nombre must not exceed 200 characters");
        }
    }

    private static void ValidateTipoDispositivo(TipoDispositivoEnum tipoDispositivo)
    {
        if (!Enum.IsDefined(typeof(TipoDispositivoEnum), tipoDispositivo))
        {
            throw new ValidationException("TipoDispositivo", "Tipo de dispositivo must be escritorio, tablet, or móvil");
        }
    }
}