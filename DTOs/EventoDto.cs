using System.Text.Json.Serialization;

namespace wireframe_api.DTOs;

public class EventoDto
{
    [JsonPropertyName("tipo")]
    public string Tipo { get; set; } = string.Empty;

    [JsonPropertyName("idProyecto")]
    public string? IdProyecto { get; set; }

    [JsonPropertyName("nombre")]
    public string? Nombre { get; set; }

    [JsonPropertyName("idUsuario")]
    public string? IdUsuario { get; set; }

    [JsonPropertyName("idComponente")]
    public string? IdComponente { get; set; }

    [JsonPropertyName("idRequisito")]
    public string? IdRequisito { get; set; }

    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}