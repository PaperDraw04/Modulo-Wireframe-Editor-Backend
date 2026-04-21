namespace wireframe_api.Models;

public class Proyecto
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Nombre { get; set; } = string.Empty;
    public TipoDispositivoEnum TipoDispositivo { get; set; }
    public List<Componente> Componentes { get; set; } = new();
    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
    public DateTime ModificadoEn { get; set; } = DateTime.UtcNow;
}