using wireframe_api.Models;

namespace wireframe_api.DTOs.Responses;

public class ComponenteResponse
{
    public string Id { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public Posicion Posicion { get; set; } = new();
    public Dimension Dimension { get; set; } = new();
    public string? Etiqueta { get; set; }
    public string? RequisitoVinculado { get; set; }
    public string? ContenedorId { get; set; }
    public string? Layout { get; set; }
    public int Gap { get; set; }
    public int Padding { get; set; }
    public List<RegistroCambio> Historial { get; set; } = new();

    public static ComponenteResponse FromComponente(Componente componente)
    {
        return new ComponenteResponse
        {
            Id = componente.Id,
            Tipo = componente.Tipo.ToString(),
            Posicion = componente.Posicion,
            Dimension = componente.Dimension,
            Etiqueta = componente.Etiqueta,
            RequisitoVinculado = componente.RequisitoVinculado,
            ContenedorId = componente.ContenedorId,
            Layout = componente.Layout,
            Gap = componente.Gap,
            Padding = componente.Padding,
            Historial = componente.Historial
        };
    }
}