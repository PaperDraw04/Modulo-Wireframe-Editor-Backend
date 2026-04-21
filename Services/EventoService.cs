using System.Net.Http;
using System.Net.Http.Json;
using wireframe_api.Config;
using wireframe_api.DTOs;

namespace wireframe_api.Services;

public class EventoService : IEventoService
{
    private readonly HttpClient _httpClient;
    private readonly AgileCoreConfig _config;

    public EventoService(HttpClient httpClient, AgileCoreConfig config)
    {
        _httpClient = httpClient;
        _config = config;
        _httpClient.Timeout = TimeSpan.FromMilliseconds(_config.TimeoutMs);
    }

    public Task PublicarAsync(EventoDto evento)
    {
        // Fire-and-forget: don't await - post and forget
        var content = JsonContent.Create(evento);
        _ = _httpClient.PostAsync(_config.EventsEndpoint, content);
        return Task.CompletedTask;
    }

    public Task PublicarProyectoCreadoAsync(string proyectoId, string nombre, string userId)
    {
        var evento = new EventoDto
        {
            Tipo = "PROYECTO_CREADO",
            IdProyecto = proyectoId,
            Nombre = nombre,
            IdUsuario = userId,
            Timestamp = DateTime.UtcNow
        };
        return PublicarAsync(evento);
    }

    public Task PublicarComponenteVinculadoAsync(string componenteId, string requisitoId, string proyectoId)
    {
        var evento = new EventoDto
        {
            Tipo = "COMPONENTE_VINCULADO",
            IdComponente = componenteId,
            IdRequisito = requisitoId,
            IdProyecto = proyectoId,
            Timestamp = DateTime.UtcNow
        };
        return PublicarAsync(evento);
    }
}