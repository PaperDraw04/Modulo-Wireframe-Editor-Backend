using wireframe_api.Models;

namespace wireframe_api.DTOs.Requests;

public class CrearComponenteRequest
{
    public TipoComponenteEnum Tipo { get; set; }
    public Posicion Posicion { get; set; } = new();
    public Dimension Dimension { get; set; } = new();
    public string? Etiqueta { get; set; }
    public string? RequisitoVinculado { get; set; }
    public string? ContenedorId { get; set; }
    public string? Layout { get; set; }
    public int Gap { get; set; } = 0;
    public int Padding { get; set; } = 0;
}