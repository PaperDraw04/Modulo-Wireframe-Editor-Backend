using Microsoft.AspNetCore.Mvc;
using wireframe_api.DTOs.Requests;
using wireframe_api.DTOs.Responses;
using wireframe_api.Services;

namespace wireframe_api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProyectosController(IProyectoService proyectoService) : ControllerBase
{
    private readonly IProyectoService _proyectoService = proyectoService;

    [HttpPost]
    public async Task<ActionResult<ProyectoResponse>> Create([FromBody] CrearProyectoRequest request)
    {
        var created = await _proyectoService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpGet]
    public async Task<ActionResult<List<ProyectoMetadataResponse>>> GetAll()
    {
        var proyectos = await _proyectoService.GetAllAsync();
        return Ok(proyectos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProyectoResponse>> GetById(string id)
    {
        var proyecto = await _proyectoService.GetByIdAsync(id);
        if (proyecto is null)
        {
            return NotFound();
        }
        return Ok(proyecto);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ProyectoResponse>> Update(string id, [FromBody] ActualizarProyectoRequest request)
    {
        var updated = await _proyectoService.UpdateAsync(id, request);
        if (updated is null)
        {
            return NotFound();
        }
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var deleted = await _proyectoService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound();
        }
        return NoContent();
    }
}