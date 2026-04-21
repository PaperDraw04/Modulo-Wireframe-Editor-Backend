using wireframe_api.Models;

namespace wireframe_api.DTOs.Responses;

public class ProyectoResponse
{
    public string Id { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string TipoDispositivo { get; set; } = string.Empty;
    public List<ComponenteResponse> Componentes { get; set; } = new();
    public DateTime CreadoEn { get; set; }
    public DateTime ModificadoEn { get; set; }

    public static ProyectoResponse FromProyecto(Proyecto proyecto)
    {
        return new ProyectoResponse
        {
            Id = proyecto.Id,
            Nombre = proyecto.Nombre,
            TipoDispositivo = proyecto.TipoDispositivo.ToString(),
            Componentes = proyecto.Componentes.Select(ComponenteResponse.FromComponente).ToList(),
            CreadoEn = proyecto.CreadoEn,
            ModificadoEn = proyecto.ModificadoEn
        };
    }
}