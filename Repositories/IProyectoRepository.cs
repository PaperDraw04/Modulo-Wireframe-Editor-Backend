using wireframe_api.Models;

namespace wireframe_api.Repositories;

public interface IProyectoRepository
{
    Task<Proyecto> CreateAsync(Proyecto proyecto);
    Task<List<Proyecto>> GetAllAsync();
    Task<Proyecto?> GetByIdAsync(string id);
    Task<Proyecto?> UpdateAsync(Proyecto proyecto);
    Task<bool> DeleteAsync(string id);
}