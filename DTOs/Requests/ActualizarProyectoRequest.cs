using wireframe_api.Models;

namespace wireframe_api.DTOs.Requests;

public class ActualizarProyectoRequest
{
    public string? Nombre { get; set; }
    public TipoDispositivoEnum? TipoDispositivo { get; set; }
}