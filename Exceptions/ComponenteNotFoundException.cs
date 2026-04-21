namespace wireframe_api.Exceptions;

public class ComponenteNotFoundException : Exception
{
    public string ComponenteId { get; }

    public ComponenteNotFoundException(string componenteId)
        : base($"Component with id '{componenteId}' does not exist")
    {
        ComponenteId = componenteId;
    }
}