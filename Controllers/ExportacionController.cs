using Microsoft.AspNetCore.Mvc;
using wireframe_api.Config;
using wireframe_api.DTOs.Responses;
using wireframe_api.Models;
using wireframe_api.Services;

namespace wireframe_api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExportacionController(
    IProyectoService proyectoService, 
    ISerializacionService serializacionService,
    PermissionsConfig permissionsConfig) : ControllerBase
{
    private readonly IProyectoService _proyectoService = proyectoService;
    private readonly ISerializacionService _serializacionService = serializacionService;
    private readonly PermissionsConfig _permissionsConfig = permissionsConfig;

    [HttpGet("~/api/proyectos/{id}/xml")]
    public async Task<IActionResult> ExportXml(string id)
    {
        try
        {
            var proyecto = await _proyectoService.GetByIdAsync(id);
            
            if (proyecto is null)
            {
                return NotFound();
            }

            var proyectoModel = FromResponse(proyecto);
            var xml = _serializacionService.ToXml(proyectoModel);
            return Content(xml, "application/xml");
        }
        catch
        {
            return StatusCode(500, new
            {
                error = "SerializationError",
                message = "Failed to generate XML",
                details = "Internal serialization error"
            });
        }
    }

    [HttpGet("~/api/proyectos/{id}/exportar")]
    public async Task<IActionResult> ExportarConPermiso(string id)
    {
        // Check if permission is required
        if (_permissionsConfig.RequirePermissionForExport)
        {
            // For now, we assume permission check would happen here
            // In production, this would verify the user has permission to export
            // TODO: Extract user from JWT claims and verify permission
            var hasPermission = true; // TODO: Replace with actual permission check
            if (!hasPermission)
            {
                return StatusCode(403, new
                {
                    error = "Forbidden",
                    message = "Permission denied",
                    Details = "You do not have permission to export this project"
                });
            }
        }

        try
        {
            var proyecto = await _proyectoService.GetByIdAsync(id);
            
            if (proyecto is null)
            {
                return NotFound();
            }

            var proyectoModel = FromResponse(proyecto);
            var xml = _serializacionService.ToXml(proyectoModel);
            var fileName = $"{SanitizeFileName(proyecto.Nombre)}.xml";
            
            return File(System.Text.Encoding.UTF8.GetBytes(xml), "application/xml", fileName);
        }
        catch
        {
            return StatusCode(500, new
            {
                error = "SerializationError",
                message = "Failed to generate XML",
                details = "Internal serialization error"
            });
        }
    }

    private static Proyecto FromResponse(ProyectoResponse response)
    {
        var tipoDispositivo = Enum.Parse<TipoDispositivoEnum>(response.TipoDispositivo, true);
        var componentes = response.Componentes?.Select(c =>
        {
            var tipo = Enum.Parse<TipoComponenteEnum>(c.Tipo, true);
            return new Componente
            {
                Id = c.Id,
                Tipo = tipo,
                Posicion = c.Posicion,
                Dimension = c.Dimension,
                Etiqueta = c.Etiqueta ?? string.Empty,
                RequisitoVinculado = c.RequisitoVinculado,
                ContenedorId = c.ContenedorId,
                Layout = c.Layout,
                Gap = c.Gap,
                Padding = c.Padding,
                Historial = c.Historial
            };
        }).ToList() ?? new List<Componente>();

        return new Proyecto
        {
            Id = response.Id,
            Nombre = response.Nombre,
            TipoDispositivo = tipoDispositivo,
            Componentes = componentes,
            CreadoEn = response.CreadoEn,
            ModificadoEn = response.ModificadoEn
        };
    }

    private static string SanitizeFileName(string nombre)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var sanitized = string.Join("_", nombre.Split(invalid, StringSplitOptions.RemoveEmptyEntries));
        return string.IsNullOrWhiteSpace(sanitized) ? "proyecto" : sanitized;
    }
}