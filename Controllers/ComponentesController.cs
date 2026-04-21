using Microsoft.AspNetCore.Mvc;
using wireframe_api.DTOs.Requests;
using wireframe_api.DTOs.Responses;
using wireframe_api.Models;
using wireframe_api.Services;

namespace wireframe_api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ComponentesController(IComponenteService componenteService, IProyectoService proyectoService) : ControllerBase
{
    private readonly IComponenteService _componenteService = componenteService;
    private readonly IProyectoService _proyectoService = proyectoService;

    [HttpPost("~/api/proyectos/{proyectoId}/componentes")]
    public async Task<ActionResult<ComponenteResponse>> Create(
        string proyectoId,
        [FromBody] CrearComponenteRequest request)
    {
        // Verify project exists first
        var proyecto = await _proyectoService.GetByIdAsync(proyectoId);
        if (proyecto is null)
        {
            return NotFound(new ErrorResponse
            {
                Error = "NotFound",
                Message = "Project not found",
                Details = $"The project with id '{proyectoId}' does not exist"
            });
        }

        // Get userId from JWT claims (for now, use a placeholder)
        var userId = "system"; // TODO: Extract from JWT
        var created = await _componenteService.CreateAsync(proyectoId, request, userId);
        return CreatedAtAction(nameof(GetById), new { id = created?.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ComponenteResponse>> Update(
        string id,
        [FromBody] ActualizarComponenteRequest request)
    {
        // Find the component's project
        var proyecto = await _proyectoService.GetByComponenteIdAsync(id);
        if (proyecto is null)
        {
            return NotFound(new ErrorResponse
            {
                Error = "NotFound",
                Message = "Component not found",
                Details = $"The component with id '{id}' does not exist"
            });
        }

        var userId = "system"; // TODO: Extract from JWT
        var updated = await _componenteService.UpdateAsync(proyecto.Id, id, request, userId);
        if (updated is null)
        {
            return NotFound(new ErrorResponse
            {
                Error = "NotFound",
                Message = "Component not found",
                Details = $"The component with id '{id}' does not exist"
            });
        }
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        // Find the component's project
        var proyecto = await _proyectoService.GetByComponenteIdAsync(id);
        if (proyecto is null)
        {
            return NotFound(new ErrorResponse
            {
                Error = "NotFound",
                Message = "Component not found",
                Details = $"The component with id '{id}' does not exist"
            });
        }

        var deleted = await _componenteService.DeleteAsync(proyecto.Id, id);
        if (!deleted)
        {
            return NotFound(new ErrorResponse
            {
                Error = "NotFound",
                Message = "Component not found",
                Details = $"The component with id '{id}' does not exist"
            });
        }
        return NoContent();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ComponenteResponse>> GetById(string id)
    {
        var proyecto = await _proyectoService.GetByComponenteIdAsync(id);
        if (proyecto is null)
        {
            return NotFound(new ErrorResponse
            {
                Error = "NotFound",
                Message = "Component not found",
                Details = $"The component with id '{id}' does not exist"
            });
        }

        var componente = proyecto.Componentes?.FirstOrDefault(c => c.Id == id);
        if (componente is null)
        {
            return NotFound(new ErrorResponse
            {
                Error = "NotFound",
                Message = "Component not found",
                Details = $"The component with id '{id}' does not exist"
            });
        }

        return Ok(componente);
    }

    [HttpPut("{id}/requisito")]
    public async Task<ActionResult<ComponenteResponse>> VinculaRequisito(string id, [FromBody] VinculaRequisitoRequest request)
    {
        if (string.IsNullOrWhiteSpace(request?.RequisitoId))
        {
            return BadRequest(new ErrorResponse
            {
                Error = "ValidationError",
                Message = "RequisitoId is required",
                Details = "You must provide a RequisitoId in the request body"
            });
        }

        var linked = await _componenteService.VinculaRequisitoAsync(id, request.RequisitoId);
        if (linked is null)
        {
            return NotFound(new ErrorResponse
            {
                Error = "NotFound",
                Message = "Component not found",
                Details = $"The component with id '{id}' does not exist"
            });
        }
        return Ok(linked);
    }

    [HttpGet("{id}/historial")]
    public async Task<ActionResult<List<RegistroCambio>>> GetHistorial(string id)
    {
        var proyecto = await _proyectoService.GetByComponenteIdAsync(id);
        if (proyecto is null)
        {
            return NotFound(new ErrorResponse
            {
                Error = "NotFound",
                Message = "Component not found",
                Details = $"The component with id '{id}' does not exist"
            });
        }

        var componente = proyecto.Componentes?.FirstOrDefault(c => c.Id == id);
        if (componente is null)
        {
            return NotFound(new ErrorResponse
            {
                Error = "NotFound",
                Message = "Component not found",
                Details = $"The component with id '{id}' does not exist"
            });
        }

        return Ok(componente.Historial ?? new List<RegistroCambio>());
    }
}