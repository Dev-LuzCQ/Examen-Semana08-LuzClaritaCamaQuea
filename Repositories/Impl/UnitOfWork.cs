using System.Collections;
using Examen_Semena08_LuzCamaQuea.Models;
using Examen_Semena08_LuzCamaQuea.Repositories.Interfaces;

namespace Examen_Semena08_LuzCamaQuea.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private Hashtable? _repositories;
    private readonly ExamenDbContext _context;

    public IClienteRepository Clientes { get; }
    public IProductoRepository Productos { get; }
    public IOrderRepository Orders { get; }

    public UnitOfWork(ExamenDbContext context)
    {
        _context = context;
        _repositories = new Hashtable();
        Clientes = new ClienteRepository(_context);
        Productos = new ProductoRepository(_context);
        Orders = new OrderRepository(_context);
    }

    public IRepository<TEntity> GetRepository<TEntity>() where TEntity : class
    {
        string type = typeof(TEntity).Name;

        if (_repositories.ContainsKey(type))
        {
            return (IRepository<TEntity>)_repositories[type]!;
        }

        var repositoryType = typeof(Repository<>);
        object? repositoryInstance = Activator.CreateInstance(
            repositoryType.MakeGenericType(typeof(TEntity)), 
            _context
        );

        if (repositoryInstance != null)
        {
            _repositories.Add(type, repositoryInstance);
            return (IRepository<TEntity>)repositoryInstance;
        }

        throw new Exception($"Could not create repository instance for type {type}");
    }
    
    public int SaveChanges()
    {
        return _context.SaveChanges();
    }
    
    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}