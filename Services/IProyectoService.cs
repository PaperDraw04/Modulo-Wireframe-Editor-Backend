using wireframe_api.DTOs.Requests;
using wireframe_api.DTOs.Responses;

namespace wireframe_api.Services;

public interface IProyectoService
{
    Task<ProyectoResponse> CreateAsync(CrearProyectoRequest request);
    Task<List<ProyectoMetadataResponse>> GetAllAsync();
    Task<ProyectoResponse?> GetByIdAsync(string id);
    Task<ProyectoResponse?> UpdateAsync(string id, ActualizarProyectoRequest request);
    Task<bool> DeleteAsync(string id);
    Task<ProyectoResponse?> GetByComponenteIdAsync(string componenteId);
}