using Examen_Semena08_LuzCamaQuea.Models;
using Examen_Semena08_LuzCamaQuea.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Examen_Semena08_LuzCamaQuea.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly ExamenDbContext _context;

    public Repository(ExamenDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<T>> GetAll() =>
        await _context.Set<T>().ToListAsync();

    public async Task<T?> GetById(int id) =>
        await _context.Set<T>().FindAsync(id);

    public async Task Add(T entity)
    {
        await _context.Set<T>().AddAsync(entity);
    }

    public async Task Update(T entity)
    {
        _context.Set<T>().Update(entity);
    }

    public async Task Delete(int id)
    {
        var entity = await _context.Set<T>().FindAsync(id);
        if (entity != null)
            _context.Set<T>().Remove(entity);
    }
}