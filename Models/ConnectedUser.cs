namespace wireframe_api.Models;

public class ConnectedUser
{
    public string ConnectionId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string ProyectoId { get; set; } = string.Empty;
    public DateTime ConectadoEn { get; set; } = DateTime.UtcNow;
}