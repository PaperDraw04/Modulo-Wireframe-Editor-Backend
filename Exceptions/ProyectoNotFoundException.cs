namespace wireframe_api.Exceptions;

public class ProyectoNotFoundException : Exception
{
    public string ProyectoId { get; }

    public ProyectoNotFoundException(string proyectoId)
        : base($"Project with id '{proyectoId}' does not exist")
    {
        ProyectoId = proyectoId;
    }
}