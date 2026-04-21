namespace wireframe_api.Models;

public class RegistroCambio
{
    public string Autor { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string TipoCambio { get; set; } = string.Empty;
}