using wireframe_api.Models;

namespace wireframe_api.DTOs.Responses;

/// <summary>
/// Lightweight response for listing projects (without components for performance)
/// </summary>
public class ProyectoMetadataResponse
{
    public string Id { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string TipoDispositivo { get; set; } = string.Empty;
    public DateTime CreadoEn { get; set; }
    public DateTime ModificadoEn { get; set; }
    public int CantidadComponentes { get; set; }

    public static ProyectoMetadataResponse FromProyecto(Proyecto proyecto, int cantidadComponentes = 0)
    {
        return new ProyectoMetadataResponse
        {
            Id = proyecto.Id,
            Nombre = proyecto.Nombre,
            TipoDispositivo = proyecto.TipoDispositivo.ToString(),
            CreadoEn = proyecto.CreadoEn,
            ModificadoEn = proyecto.ModificadoEn,
            CantidadComponentes = cantidadComponentes > 0 ? cantidadComponentes : (proyecto.Componentes?.Count ?? 0)
        };
    }
}
