using wireframe_api.DTOs.Requests;
using wireframe_api.DTOs.Responses;

namespace wireframe_api.Services;

public interface IComponenteService
{
    Task<ComponenteResponse?> CreateAsync(string proyectoId, CrearComponenteRequest request, string userId);
    Task<ComponenteResponse?> UpdateAsync(string proyectoId, string componenteId, ActualizarComponenteRequest request, string userId);
    Task<bool> DeleteAsync(string proyectoId, string componenteId);
    Task<ComponenteResponse?> VinculaRequisitoAsync(string componenteId, string requisitoId);
}