using wireframe_api.Models;

namespace wireframe_api.DTOs.Requests;

public class CrearProyectoRequest
{
    public string Nombre { get; set; } = string.Empty;
    public TipoDispositivoEnum TipoDispositivo { get; set; }
}