using wireframe_api.Models;

namespace wireframe_api.DTOs.Requests;

public class ActualizarComponenteRequest
{
    public TipoComponenteEnum? Tipo { get; set; }
    public Posicion? Posicion { get; set; }
    public Dimension? Dimension { get; set; }
    public string? Etiqueta { get; set; }
    public string? RequisitoVinculado { get; set; }
    public string? ContenedorId { get; set; }
    public string? Layout { get; set; }
    public int? Gap { get; set; }
    public int? Padding { get; set; }
}