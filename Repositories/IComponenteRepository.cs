using wireframe_api.Models;

namespace wireframe_api.Repositories;

public interface IComponenteRepository
{
    Task<Componente?> GetByIdAsync(string proyectoId, string componenteId);
    Task<Componente> AddAsync(string proyectoId, Componente componente);
    Task<Componente?> UpdateAsync(string proyectoId, Componente componente);
    Task<bool> DeleteAsync(string proyectoId, string componenteId);
    Task UpdateNestedContenedorAsync(string proyectoId, string contenedorId);
}