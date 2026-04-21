namespace wireframe_api.Config;

public class AgileCoreConfig
{
    public string EventsEndpoint { get; set; } = "http://localhost:5000/api/events";
    public int TimeoutMs { get; set; } = 5000;
}