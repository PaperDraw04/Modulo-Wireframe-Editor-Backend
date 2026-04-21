using MongoDB.Driver;
using wireframe_api.Models;

namespace wireframe_api.Repositories;

public class ComponenteRepository : IComponenteRepository
{
    private readonly IMongoCollection<Proyecto> _proyectos;

    public ComponenteRepository(IMongoDatabase database)
    {
        _proyectos = database.GetCollection<Proyecto>("proyectos");
    }

    public async Task<Componente?> GetByIdAsync(string proyectoId, string componenteId)
    {
        var proyecto = await _proyectos.Find(p => p.Id == proyectoId).FirstOrDefaultAsync();
        return proyecto?.Componentes.FirstOrDefault(c => c.Id == componenteId);
    }

    public async Task<Componente> AddAsync(string proyectoId, Componente componente)
    {
        var update = Builders<Proyecto>.Update.Push(p => p.Componentes, componente);
        await _proyectos.UpdateOneAsync(p => p.Id == proyectoId, update);
        
        var proyecto = await _proyectos.Find(p => p.Id == proyectoId).FirstOrDefaultAsync();
        return componente;
    }

    public async Task<Componente?> UpdateAsync(string proyectoId, Componente componente)
    {
        var filter = Builders<Proyecto>.Filter.And(
            Builders<Proyecto>.Filter.Eq(p => p.Id, proyectoId),
            Builders<Proyecto>.Filter.ElemMatch(p => p.Componentes, c => c.Id == componente.Id));
        
        var update = Builders<Proyecto>.Update.Set(p => p.Componentes[-1], componente);
        await _proyectos.UpdateOneAsync(filter, update);
        
        return await GetByIdAsync(proyectoId, componente.Id);
    }

    public async Task<bool> DeleteAsync(string proyectoId, string componenteId)
    {
        var update = Builders<Proyecto>.Update.PullFilter(p => p.Componentes, c => c.Id == componenteId);
        var result = await _proyectos.UpdateOneAsync(p => p.Id == proyectoId, update);
        return result.ModifiedCount > 0;
    }

    public async Task UpdateNestedContenedorAsync(string proyectoId, string contenedorId)
    {
        var filter = Builders<Proyecto>.Filter.And(
            Builders<Proyecto>.Filter.Eq(p => p.Id, proyectoId),
            Builders<Proyecto>.Filter.ElemMatch(p => p.Componentes, c => c.Id == contenedorId));
        
        var update = Builders<Proyecto>.Update.Set(p => p.Componentes[-1].ContenedorId, null);
        await _proyectos.UpdateOneAsync(filter, update);
    }
}