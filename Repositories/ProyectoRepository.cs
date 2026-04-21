using MongoDB.Driver;
using wireframe_api.Models;

namespace wireframe_api.Repositories;

public class ProyectoRepository : IProyectoRepository
{
    private readonly IMongoCollection<Proyecto> _proyectos;

    public ProyectoRepository(IMongoDatabase database)
    {
        _proyectos = database.GetCollection<Proyecto>("proyectos");
    }

    public async Task<Proyecto> CreateAsync(Proyecto proyecto)
    {
        await _proyectos.InsertOneAsync(proyecto);
        return proyecto;
    }

    public async Task<List<Proyecto>> GetAllAsync()
    {
        return await _proyectos.Find(_ => true).ToListAsync();
    }

    public async Task<Proyecto?> GetByIdAsync(string id)
    {
        return await _proyectos.Find(p => p.Id == id).FirstOrDefaultAsync();
    }

    public async Task<Proyecto?> UpdateAsync(Proyecto proyecto)
    {
        return await _proyectos.FindOneAndReplaceAsync(
            p => p.Id == proyecto.Id,
            proyecto,
            new FindOneAndReplaceOptions<Proyecto> { ReturnDocument = ReturnDocument.After });
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _proyectos.DeleteOneAsync(p => p.Id == id);
        return result.DeletedCount > 0;
    }
}