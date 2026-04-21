using MongoDB.Driver;
using wireframe_api.Config;
using wireframe_api.DTOs.Responses;
using wireframe_api.Exceptions;
using wireframe_api.Hubs;
using wireframe_api.Repositories;
using wireframe_api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

// Configure CORS for SignalR and frontend
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:4200", "http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// Configure MongoDB
var mongoConnectionString = builder.Configuration["MongoDB:ConnectionString"] ?? "mongodb://localhost:27017";
var mongoDatabaseName = builder.Configuration["MongoDB:DatabaseName"] ?? "wireframe_db";

var mongoClient = new MongoClient(mongoConnectionString);
var mongoDatabase = mongoClient.GetDatabase(mongoDatabaseName);

builder.Services.AddSingleton(mongoDatabase);

// Register Configuration
builder.Services.Configure<AgileCoreConfig>(builder.Configuration.GetSection("AgileCore"));
builder.Services.Configure<PermissionsConfig>(builder.Configuration.GetSection("Permissions"));
builder.Services.AddSingleton(sp => builder.Configuration.GetSection("AgileCore").Get<AgileCoreConfig>() ?? new AgileCoreConfig());
builder.Services.AddSingleton(sp => builder.Configuration.GetSection("Permissions").Get<PermissionsConfig>() ?? new PermissionsConfig());

// Register HttpClient for EventoService
builder.Services.AddSingleton<HttpClient>();
builder.Services.AddSingleton<IEventoService, EventoService>();

// Register Repositories
builder.Services.AddScoped<IProyectoRepository, ProyectoRepository>();
builder.Services.AddScoped<IComponenteRepository, ComponenteRepository>();

// Register Services
builder.Services.AddScoped<IProyectoService, ProyectoService>();
builder.Services.AddScoped<IComponenteService, ComponenteService>();
builder.Services.AddScoped<ISerializacionService, SerializacionService>();

// Register User Presence Service (singleton for real-time tracking)
builder.Services.AddSingleton<IUserPresenceService, UserPresenceService>();

// Register SignalR
builder.Services.AddSignalR();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseRouting();

// Enable CORS
app.UseCors();

// Apply global exception handler
app.UseExceptionHandler("/error");

app.MapControllers();

// Map SignalR Hub
app.MapHub<WireframeHub>("/hubs/wireframe");

app.Run();

app.Map("/error", (HttpContext context) =>
{
    context.Response.StatusCode = 500;
    context.Response.ContentType = "application/json";
    return context.Response.WriteAsJsonAsync(new ErrorResponse
    {
        Error = "InternalServerError",
        Message = "An unexpected error occurred",
        Details = "Please contact the system administrator"
    });
});