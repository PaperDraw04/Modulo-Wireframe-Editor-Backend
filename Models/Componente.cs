namespace wireframe_api.Models;

public class Componente
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public TipoComponenteEnum Tipo { get; set; }
    public Posicion Posicion { get; set; } = new();
    public Dimension Dimension { get; set; } = new();
    public string Etiqueta { get; set; } = string.Empty;
    public string? RequisitoVinculado { get; set; }
    public string? ContenedorId { get; set; }
    public string? Layout { get; set; }
    public int Gap { get; set; } = 0;
    public int Padding { get; set; } = 0;
    public List<RegistroCambio> Historial { get; set; } = new();
}

public class Posicion
{
    public int X { get; set; }
    public int Y { get; set; }
}

public class Dimension
{
    public int Width { get; set; }
    public int Height { get; set; }
}