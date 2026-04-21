using wireframe_api.DTOs;

namespace wireframe_api.Services;

public interface IEventoService
{
    Task PublicarAsync(EventoDto evento);
    Task PublicarProyectoCreadoAsync(string proyectoId, string nombre, string userId);
    Task PublicarComponenteVinculadoAsync(string componenteId, string requisitoId, string proyectoId);
}